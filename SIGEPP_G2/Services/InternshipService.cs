using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Internships;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class InternshipService(
    FirebaseService firebase,
    IFirestoreRepository<Internship> internships,
    IFirestoreRepository<Company> companies,
    IFirestoreRepository<AppUser> users,
    IStorageService storage,
    ICertificateService certificates,
    INotificationService notifications) : IInternshipService
{
    private static readonly string[] ValidStatuses =
    {
        AppConstants.InternshipStatus.InProgress,
        AppConstants.InternshipStatus.Finished,
        AppConstants.InternshipStatus.Cancelled
    };

    private static readonly TimeSpan SignedUrlDuration = TimeSpan.FromMinutes(15);
    
    public async Task<List<InternshipDto>> GetMineAsync(string studentId)
    {
        var list = await internships.QueryAsync(c => c.WhereEqualTo("StudentId", studentId));
        return list.OrderByDescending(i => i.StartDate).Select(InternshipDto.From).ToList();
    }

    public async Task<List<InternshipDto>> GetByCompanyAsync(string companyId, string? status)
    {
        ValidateStatus(status);
        var list = await internships.QueryAsync(c => c.WhereEqualTo("CompanyId", companyId));

        return list
            .Where(i => string.IsNullOrWhiteSpace(status) || i.Status == status)
            .OrderByDescending(i => i.StartDate)
            .Select(InternshipDto.From)
            .ToList();
    }
    
    public async Task<List<InternshipDto>> GetForAdminAsync(string? status, string? career, string? companyId)
    {
        ValidateStatus(status);

        var list = string.IsNullOrWhiteSpace(status)
            ? await internships.GetAllAsync()
            : await internships.QueryAsync(c => c.WhereEqualTo("Status", status));

        IEnumerable<Internship> query = list;

        if (!string.IsNullOrWhiteSpace(career))
            query = query.Where(i => string.Equals(i.Career, career.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(companyId))
            query = query.Where(i => i.CompanyId == companyId);

        return query.OrderByDescending(i => i.StartDate).Select(InternshipDto.From).ToList();
    }
    
    public async Task<InternshipDto> GetDetailAsync(string id, string userId, string role, string? companyId)
    {
        var internship = await GetAuthorizedAsync(id, userId, role, companyId);
        return InternshipDto.From(internship);
    }
    
    public async Task<InternshipDto> SaveEvaluationAsync(
        string companyId, string userId, string id, SaveFinalEvaluationRequest request)
    {
        await EnsureResponsibleAsync(companyId, userId);

        var result = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var internshipRef = internships.DocumentRef(id);
            var snap = await tx.GetSnapshotAsync(internshipRef);
            if (!snap.Exists) throw AppException.NotFound("La práctica no existe.");

            var internship = snap.ConvertTo<Internship>();
            if (internship.CompanyId != companyId) throw AppException.NotFound("La práctica no existe.");

            if (internship.Status != AppConstants.InternshipStatus.InProgress)
                throw AppException.Conflict("La práctica no está en curso.", "internship_not_in_progress");

            if (internship.FinalEvaluation is not null)
                throw AppException.Conflict("La evaluación final ya fue registrada.", "evaluation_exists");

            if (internship.ValidatedHours < internship.RequiredHours)
                throw AppException.Conflict(
                    $"Aún faltan {Math.Round(internship.RequiredHours - internship.ValidatedHours, 2)} horas por validar " +
                    "para poder registrar la evaluación final.", "hours_incomplete");

            var now = DateTime.UtcNow;
            internship.FinalEvaluation = new FinalEvaluation
            {
                Score = request.Score,
                Comments = request.Comments.Trim(),
                EvaluatedBy = userId,
                EvaluatedAt = now
            };
            internship.UpdatedAt = now;
            internship.StatusHistory.Add(new StatusChange
            {
                Status = internship.Status,
                ChangedBy = userId,
                ChangedAt = now,
                Comment = "Evaluación final registrada por la empresa"
            });

            tx.Set(internshipRef, internship);
            return internship;
        });

        return InternshipDto.From(result);
    }
    public async Task<InternshipDto> CloseAsync(string adminId, string id)
    {
        var current = await internships.GetByIdAsync(id)
                      ?? throw AppException.NotFound("La práctica no existe.");

        EnsureCanClose(current);

        var student = await users.GetByIdAsync(current.StudentId)
                      ?? throw AppException.NotFound("El estudiante de la práctica no existe.");

        
        current.EndDate = DateTime.UtcNow;
        var pdf = certificates.Generate(current, student);
        var path = $"{AppConstants.StoragePaths.InternshipsCertificates}{id}.pdf";

        await using (var stream = new MemoryStream(pdf))
            await storage.UploadAsync(path, stream, "application/pdf");

        try
        {
            var result = await firebase.Db.RunTransactionAsync(async tx =>
            {
                var internshipRef = internships.DocumentRef(id);
                var snap = await tx.GetSnapshotAsync(internshipRef);
                var internship = snap.ConvertTo<Internship>();

                EnsureCanClose(internship); // se revalida dentro de la transacción

                var now = DateTime.UtcNow;
                internship.Status = AppConstants.InternshipStatus.Finished;
                internship.EndDate = now;
                internship.ClosedBy = adminId;
                internship.CertificatePath = path;
                internship.UpdatedAt = now;
                internship.StatusHistory.Add(new StatusChange
                {
                    Status = AppConstants.InternshipStatus.Finished,
                    ChangedBy = adminId,
                    ChangedAt = now,
                    Comment = "Práctica cerrada por la coordinación. Constancia emitida"
                });

                tx.Set(internshipRef, internship);

                notifications.AddTo(tx, internship.StudentId, AppConstants.NotificationType.InternshipClosed,
                    "Práctica finalizada",
                    "La coordinación cerró tu práctica. Ya puedes descargar tu constancia de finalización.",
                    internship.Id);

                return internship;
            });

            return InternshipDto.From(result);
        }
        catch
        {
            await storage.DeleteQuietlyAsync(path);
            throw;
        }
    }
    
    public async Task<CertificateDto> GetCertificateAsync(string id, string userId, string role, string? companyId)
    {
        var internship = await GetAuthorizedAsync(id, userId, role, companyId);

        if (internship.Status != AppConstants.InternshipStatus.Finished ||
            string.IsNullOrEmpty(internship.CertificatePath))
            throw AppException.Conflict("La constancia estará disponible cuando la coordinación cierre la práctica.",
                "certificate_not_available");

        return new CertificateDto
        {
            Url = storage.GetSignedUrl(internship.CertificatePath, SignedUrlDuration),
            ExpiresAt = DateTime.UtcNow.Add(SignedUrlDuration)
        };
    }
    
    private static void EnsureCanClose(Internship internship)
    {
        if (internship.Status != AppConstants.InternshipStatus.InProgress)
            throw AppException.Conflict("La práctica no está en curso.", "internship_not_in_progress");

        if (internship.ValidatedHours < internship.RequiredHours)
            throw AppException.Conflict(
                $"El estudiante aún no completa las horas requeridas " +
                $"({internship.ValidatedHours} de {internship.RequiredHours} validadas).", "hours_incomplete");

        if (internship.FinalEvaluation is null)
            throw AppException.Conflict("La empresa aún no ha registrado la evaluación final.", "evaluation_missing");
    }
    
    private async Task EnsureResponsibleAsync(string companyId, string userId)
    {
        var company = await companies.GetByIdAsync(companyId)
                      ?? throw AppException.Forbidden("Tu empresa no existe.", "company_not_found");

        if (company.OwnerUserId != userId)
            throw AppException.Forbidden(
                "Solo el responsable de la empresa puede realizar esta acción.", "not_responsible");
    }
    
    private async Task<Internship> GetAuthorizedAsync(string id, string userId, string role, string? companyId)
    {
        var internship = await internships.GetByIdAsync(id)
                         ?? throw AppException.NotFound("La práctica no existe.");

        var allowed = role switch
        {
            AppConstants.Roles.Admin => true,
            AppConstants.Roles.Student => internship.StudentId == userId,
            AppConstants.Roles.Company => internship.CompanyId == companyId,
            _ => false
        };

        // 404 en lugar de 403 para no revelar prácticas ajenas
        if (!allowed) throw AppException.NotFound("La práctica no existe.");
        return internship;
    }
    
    private static void ValidateStatus(string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ValidStatuses.Contains(status))
            throw AppException.BadRequest($"Estado inválido. Valores permitidos: {string.Join(", ", ValidStatuses)}.");
    }
    
}