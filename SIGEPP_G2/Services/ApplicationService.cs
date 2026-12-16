using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Applications;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;
using AppStatus = SIGEPP_G2.Constants.AppConstants.ApplicationStatus;

namespace SIGEPP_G2.Services;

public class ApplicationService(
    FirebaseService firebase,
    IFirestoreRepository<JobApplication> applications,
    IFirestoreRepository<Position> positions,
    IFirestoreRepository<AppUser> users,
    IFirestoreRepository<Internship> internships,
    ICareerService careerService,
    IStorageService storage,
    INotificationService notifications) : IApplicationService
{
    private const long MaxFileBytes = 5 * 1024 * 1024;
    private static readonly TimeSpan SignedUrlDuration = TimeSpan.FromMinutes(15);
    
    private static readonly Dictionary<string, string> AllowedExtensions = new()
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };
    
    private static readonly Dictionary<string, string[]> CompanyTransitions = new()
    {
        [AppStatus.Sent] = new[] { AppStatus.Shortlisted, AppStatus.Interview, AppStatus.Rejected },
        [AppStatus.Shortlisted] = new[] { AppStatus.Interview, AppStatus.Selected, AppStatus.Rejected },
        [AppStatus.Interview] = new[] { AppStatus.Selected, AppStatus.Rejected },
        [AppStatus.Selected] = new[] { AppStatus.Rejected }
    };
    
    private static readonly string[] CompanySettableStatuses =
        { AppStatus.Shortlisted, AppStatus.Interview, AppStatus.Selected, AppStatus.Rejected };

    private static readonly string[] WithdrawableStatuses =
        { AppStatus.Sent, AppStatus.Shortlisted, AppStatus.Interview };
    
    public async Task<ApplicationDto> ApplyAsync(string studentId, ApplyRequest request)
    {
        var student = await GetStudentAsync(studentId);

        if (!student.IsEnabledForInternship)
            throw AppException.Forbidden(
                "Aún no has sido habilitado por la coordinación para realizar la práctica.", "not_enabled");

        ValidateDocument(request.Resume, "currículum");
        ValidateDocument(request.CoverLetter, "carta de presentación");

        var appRef = applications.Collection.Document();
        var resumePath = BuildPath(studentId, appRef.Id, "curriculum", request.Resume);
        var coverPath = BuildPath(studentId, appRef.Id, "carta", request.CoverLetter);

        await UploadAsync(request.Resume, resumePath);
        try
        {
            await UploadAsync(request.CoverLetter, coverPath);
        }
        catch
        {
            await storage.DeleteQuietlyAsync(resumePath);
            throw;
        }
        try
        {
            var created = await firebase.Db.RunTransactionAsync(async tx =>
            {
                var positionRef = positions.DocumentRef(request.PositionId);
                var positionSnap = await tx.GetSnapshotAsync(positionRef);
                if (!positionSnap.Exists)
                    throw AppException.NotFound("La plaza no existe.");

                var position = positionSnap.ConvertTo<Position>();

                if (position.Status != AppConstants.PositionStatus.Published || position.AvailableSlots <= 0)
                    throw AppException.Conflict("La plaza no está disponible para postulaciones.", "position_unavailable");

                if (!string.Equals(position.Career, student.Career, StringComparison.OrdinalIgnoreCase))
                    throw AppException.Forbidden("La plaza no corresponde a tu carrera.", "career_mismatch");

                var mineSnap = await tx.GetSnapshotAsync(
                    applications.Collection.WhereEqualTo("StudentId", studentId));
                var mine = mineSnap.Documents.Select(d => d.ConvertTo<JobApplication>()).ToList();

                var internshipSnap = await tx.GetSnapshotAsync(
                    internships.Collection.WhereEqualTo("StudentId", studentId));
                var myInternships = internshipSnap.Documents.Select(d => d.ConvertTo<Internship>()).ToList();

                var existing = mine.FirstOrDefault(a => a.PositionId == request.PositionId);
                if (existing is not null)
                    throw AppException.Conflict(
                        $"Ya postulaste a esta plaza. Estado de tu postulación: {existing.Status}.",
                        "duplicate_application");

                if (mine.Count(a => AppStatus.Active.Contains(a.Status)) >= AppConstants.Limits.MaxActiveApplications)
                    throw AppException.Conflict(
                        $"Ya tienes {AppConstants.Limits.MaxActiveApplications} postulaciones activas. " +
                        "Retira alguna antes de postular a otra plaza.", "max_active_applications");

                if (myInternships.Any(i => i.Status == AppConstants.InternshipStatus.InProgress))
                    throw AppException.Conflict("Ya tienes una práctica en curso.", "internship_in_progress");
                var application = new JobApplication
                {
                    Id = appRef.Id,
                    StudentId = studentId,
                    StudentName = student.FullName,
                    Career = student.Career ?? string.Empty,
                    PositionId = request.PositionId,
                    PositionTitle = position.Title,
                    CompanyId = position.CompanyId,
                    CompanyName = position.CompanyName,
                    ResumePath = resumePath,
                    CoverLetterPath = coverPath
                };
                ApplicationStatusHelper.Apply(application, AppStatus.Sent, studentId, "Postulación enviada");

                tx.Create(appRef, application);
                tx.Update(positionRef, new Dictionary<string, object>
                {
                    ["ApplicationsCount"] = position.ApplicationsCount + 1,
                    ["UpdatedAt"] = DateTime.UtcNow
                });

                return application;
            });

            return ApplicationDto.From(created);
        }
        catch
        {
            await storage.DeleteQuietlyAsync(resumePath);
            await storage.DeleteQuietlyAsync(coverPath);
            throw;
        }
    }
    
    public async Task<List<ApplicationDto>> GetMineAsync(string studentId)
    {
        var list = await applications.QueryAsync(c => c.WhereEqualTo("StudentId", studentId));
        return list.OrderByDescending(a => a.CreatedAt).Select(a => ApplicationDto.From(a)).ToList();
    }
    
    public async Task<ApplicationDto> WithdrawAsync(string studentId, string id)
    {
        var result = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var app = await ReadApplicationAsync(tx, id);
            if (app.StudentId != studentId)
                throw AppException.NotFound("La postulación no existe.");

            if (!WithdrawableStatuses.Contains(app.Status))
                throw AppException.Conflict(
                    $"No puedes retirar una postulación en estado '{app.Status}'.", "invalid_transition");

            ApplicationStatusHelper.Apply(app, AppStatus.Cancelled, studentId, "Retirada por el estudiante");
            tx.Set(applications.DocumentRef(id), app);
            return app;
        });
        return ApplicationDto.From(result);
    }

    public async Task<ApplicationDto> DeclineOfferAsync(string studentId, string id)
    {
        var result = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var app = await ReadApplicationAsync(tx, id);
            if (app.StudentId != studentId)
                throw AppException.NotFound("La postulación no existe.");

            if (app.Status != AppStatus.Selected || !app.OfferSent)
                throw AppException.Conflict("No tienes una oferta pendiente en esta postulación.", "no_offer");

            ApplicationStatusHelper.Apply(app, AppStatus.OfferDeclined, studentId, "Oferta rechazada por el estudiante");
            tx.Set(applications.DocumentRef(id), app);
            return app;
        });
        return ApplicationDto.From(result);
    }
    
    public async Task<AcceptOfferResult> AcceptOfferAsync(string studentId, string id)
    {
        var student = await GetStudentAsync(studentId);

        if (!student.IsEnabledForInternship)
            throw AppException.Forbidden("No estás habilitado para realizar la práctica.", "not_enabled");

        var career = await careerService.FindActiveByNameAsync(student.Career ?? string.Empty)
                     ?? throw AppException.BadRequest("Tu carrera no es válida. Contacta a la coordinación.", "invalid_career");

        return await firebase.Db.RunTransactionAsync(async tx =>
        {
            var appRef = applications.DocumentRef(id);
            var app = await ReadApplicationAsync(tx, id);

            if (app.StudentId != studentId)
                throw AppException.NotFound("La postulación no existe.");

            if (app.Status != AppStatus.Selected || !app.OfferSent)
                throw AppException.Conflict("No tienes una oferta pendiente en esta postulación.", "no_offer");

            var positionRef = positions.DocumentRef(app.PositionId);
            var positionSnap = await tx.GetSnapshotAsync(positionRef);
            if (!positionSnap.Exists)
                throw AppException.NotFound("La plaza ya no existe.");

            var position = positionSnap.ConvertTo<Position>();

            if (position.Status != AppConstants.PositionStatus.Published)
                throw AppException.Conflict("La plaza ya no está disponible.", "position_unavailable");

            if (position.FilledSlots >= position.TotalSlots)
                throw AppException.Conflict("La plaza ya no tiene cupos disponibles.", "no_slots");

            var mineSnap = await tx.GetSnapshotAsync(applications.Collection.WhereEqualTo("StudentId", studentId));
            var mine = mineSnap.Documents.Select(d => d.ConvertTo<JobApplication>()).ToList();

            var internshipSnap = await tx.GetSnapshotAsync(internships.Collection.WhereEqualTo("StudentId", studentId));
            var myInternships = internshipSnap.Documents.Select(d => d.ConvertTo<Internship>()).ToList();

            if (myInternships.Any(i => i.Status == AppConstants.InternshipStatus.InProgress))
                throw AppException.Conflict("Ya tienes una práctica en curso.", "internship_in_progress");
            
            var newFilled = position.FilledSlots + 1;
            var positionFull = newFilled >= position.TotalSlots;

            var othersInPosition = new List<JobApplication>();
            if (positionFull)
            {
                var posSnap = await tx.GetSnapshotAsync(
                    applications.Collection.WhereEqualTo("PositionId", app.PositionId));
                othersInPosition = posSnap.Documents
                    .Select(d => d.ConvertTo<JobApplication>())
                    .Where(a => a.Id != id && AppStatus.Active.Contains(a.Status))
                    .ToList();
            }
            
            var now = DateTime.UtcNow;
            
            ApplicationStatusHelper.Apply(app, AppStatus.Accepted, studentId, "Oferta aceptada por el estudiante");
            tx.Set(appRef, app);
            
            var internshipRef = internships.Collection.Document();
            var internship = new Internship
            {
                Id = internshipRef.Id,
                StudentId = studentId,
                StudentName = student.FullName,
                Career = career.Name,
                PositionId = position.Id,
                PositionTitle = position.Title,
                CompanyId = position.CompanyId,
                CompanyName = position.CompanyName,
                ApplicationId = id,
                RequiredHours = career.RequiredHours,
                Status = AppConstants.InternshipStatus.InProgress,
                StartDate = now
            };
            internship.StatusHistory.Add(new StatusChange
            {
                Status = AppConstants.InternshipStatus.InProgress,
                ChangedBy = studentId,
                ChangedAt = now,
                Comment = "Práctica iniciada"
            });
            tx.Create(internshipRef, internship);
            
            position.FilledSlots = newFilled;
            position.UpdatedAt = now;
            if (positionFull)
            {
                position.Status = AppConstants.PositionStatus.Closed;
                position.ClosedAt = now;
                position.StatusHistory.Add(new StatusChange
                {
                    Status = AppConstants.PositionStatus.Closed,
                    ChangedBy = "system",
                    ChangedAt = now,
                    Comment = "Cerrada automáticamente: cupos completos"
                });
            }
            tx.Set(positionRef, position);

            var cancelled = 0;
            foreach (var other in mine.Where(a => a.Id != id && AppStatus.Active.Contains(a.Status)))
            {
                ApplicationStatusHelper.Apply(other, AppStatus.Cancelled, studentId,
                    "Cancelada automáticamente al aceptar otra oferta");
                tx.Set(applications.DocumentRef(other.Id), other);
                cancelled++;
            }
            foreach (var other in othersInPosition)
            {
                ApplicationStatusHelper.Apply(other, AppStatus.Cancelled, "system",
                    "La plaza completó sus cupos");
                tx.Set(applications.DocumentRef(other.Id), other);
                notifications.AddTo(tx, other.StudentId, AppConstants.NotificationType.ApplicationStatusChanged,
                    "Postulación cancelada",
                    $"La plaza '{position.Title}' de {position.CompanyName} completó sus cupos y tu postulación fue cancelada.",
                    other.Id);
            }
            
            return new AcceptOfferResult
            {
                InternshipId = internshipRef.Id,
                ApplicationStatus = AppStatus.Accepted,
                PositionClosed = positionFull,
                CancelledApplications = cancelled
            };
        });
    }
    public async Task<List<ApplicationDto>> GetByPositionAsync(string companyId, string positionId, string? status)
    {
        var position = await positions.GetByIdAsync(positionId);
        if (position is null || position.CompanyId != companyId)
            throw AppException.NotFound("La plaza no existe.");

        var list = await applications.QueryAsync(c => c.WhereEqualTo("PositionId", positionId));

        var filtered = list
            .Where(a => string.IsNullOrWhiteSpace(status) || a.Status == status)
            .OrderBy(a => a.CreatedAt)
            .ToList();

        var result = new List<ApplicationDto>();
        foreach (var app in filtered)
            result.Add(ApplicationDto.From(app, student: await GetProfileAsync(app.StudentId)));

        return result;
    }
    
    public async Task<ApplicationDto> ChangeStatusAsync(
        string companyId, string userId, string id, UpdateApplicationStatusRequest request)
    {
        var newStatus = request.Status.Trim().ToLowerInvariant();
        if (!CompanySettableStatuses.Contains(newStatus))
            throw AppException.BadRequest(
                $"Estado inválido. Valores permitidos: {string.Join(", ", CompanySettableStatuses)}.", "invalid_status");

        var result = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var app = await ReadApplicationAsync(tx, id);
            if (app.CompanyId != companyId)
                throw AppException.NotFound("La postulación no existe.");

            if (!CompanyTransitions.TryGetValue(app.Status, out var allowed) || !allowed.Contains(newStatus))
                throw AppException.Conflict(
                    $"No se puede cambiar una postulación de '{app.Status}' a '{newStatus}'.", "invalid_transition");

            ApplicationStatusHelper.Apply(app, newStatus, userId, request.Comment?.Trim());
            tx.Set(applications.DocumentRef(id), app);

            var (title, message) = Describe(newStatus, app);
            notifications.AddTo(tx, app.StudentId, AppConstants.NotificationType.ApplicationStatusChanged,
                title, message, app.Id);

            return app;
        });

        return ApplicationDto.From(result);
    }
    public async Task<ApplicationDto> SendOfferAsync(string companyId, string userId, string id)
    {
        var result = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var app = await ReadApplicationAsync(tx, id);
            if (app.CompanyId != companyId)
                throw AppException.NotFound("La postulación no existe.");

            if (app.Status != AppStatus.Selected)
                throw AppException.Conflict("Solo se puede enviar oferta a una postulación seleccionada.", "not_selected");

            if (app.OfferSent)
                throw AppException.Conflict("La oferta ya fue enviada.", "offer_already_sent");

            var positionSnap = await tx.GetSnapshotAsync(positions.DocumentRef(app.PositionId));
            var position = positionSnap.ConvertTo<Position>();
            if (position.Status != AppConstants.PositionStatus.Published || position.AvailableSlots <= 0)
                throw AppException.Conflict("La plaza no tiene cupos disponibles o no está publicada.", "no_slots");

            var now = DateTime.UtcNow;
            app.OfferSent = true;
            app.OfferSentAt = now;
            app.UpdatedAt = now;
            app.StatusHistory.Add(new StatusChange
            {
                Status = AppStatus.Selected,
                ChangedBy = userId,
                ChangedAt = now,
                Comment = "Oferta de práctica enviada"
            });
            tx.Set(applications.DocumentRef(id), app);

            notifications.AddTo(tx, app.StudentId, AppConstants.NotificationType.OfferReceived,
                "Tienes una oferta de práctica",
                $"{app.CompanyName} te envió una oferta para '{app.PositionTitle}'. Puedes aceptarla o rechazarla.",
                app.Id);

            return app;
        });

        return ApplicationDto.From(result);
    }
    public async Task<ApplicationDto> GetDetailAsync(string id, string userId, string role, string? companyId)
    {
        var app = await applications.GetByIdAsync(id)
                  ?? throw AppException.NotFound("La postulación no existe.");

        switch (role)
        {
            case AppConstants.Roles.Student:
                if (app.StudentId != userId) throw AppException.NotFound("La postulación no existe.");
                break;
            case AppConstants.Roles.Company:
                if (app.CompanyId != companyId) throw AppException.NotFound("La postulación no existe.");
                break;
            case AppConstants.Roles.Admin:
                break;
            default:
                throw AppException.Forbidden("Rol no autorizado.");
        }

        var resumeUrl = string.IsNullOrEmpty(app.ResumePath)
            ? null : storage.GetSignedUrl(app.ResumePath, SignedUrlDuration);
        var coverUrl = string.IsNullOrEmpty(app.CoverLetterPath)
            ? null : storage.GetSignedUrl(app.CoverLetterPath, SignedUrlDuration);

        var profile = role == AppConstants.Roles.Student ? null : await GetProfileAsync(app.StudentId);

        return ApplicationDto.From(app, resumeUrl, coverUrl, profile);
    }
private async Task<AppUser> GetStudentAsync(string studentId)
    {
        var student = await users.GetByIdAsync(studentId)
                      ?? throw AppException.Unauthorized("El usuario ya no existe.");

        if (student.Role != AppConstants.Roles.Student)
            throw AppException.Forbidden("Solo los estudiantes pueden realizar esta acción.");

        if (!student.IsActive)
            throw AppException.Forbidden("Tu cuenta está desactivada.", "account_inactive");

        return student;
    }

    private async Task<DTOs.Applications.StudentProfileDto?> GetProfileAsync(string studentId)
    {
        var student = await users.GetByIdAsync(studentId);
        return student is null ? null : DTOs.Applications.StudentProfileDto.From(student);
    }

    private async Task<JobApplication> ReadApplicationAsync(Google.Cloud.Firestore.Transaction tx, string id)
    {
        var snap = await tx.GetSnapshotAsync(applications.DocumentRef(id));
        if (!snap.Exists)
            throw AppException.NotFound("La postulación no existe.");
        return snap.ConvertTo<JobApplication>();
    }

    private static void ValidateDocument(IFormFile? file, string label)
    {
        if (file is null || file.Length == 0)
            throw AppException.BadRequest($"El archivo de {label} es obligatorio.", "file_required");

        if (file.Length > MaxFileBytes)
            throw AppException.BadRequest($"El archivo de {label} supera el máximo de 5 MB.", "file_too_large");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.ContainsKey(ext))
            throw AppException.BadRequest($"El archivo de {label} debe ser PDF, DOC o DOCX.", "file_type");
    }

    private static string BuildPath(string studentId, string applicationId, string kind, IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return $"{AppConstants.StoragePaths.ApplicationDocuments}{studentId}/{applicationId}_{kind}{ext}";
    }

    private async Task UploadAsync(IFormFile file, string objectName)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        await using var stream = file.OpenReadStream();
        await storage.UploadAsync(objectName, stream, AllowedExtensions[ext]);
    }

    private static (string Title, string Message) Describe(string status, JobApplication app) => status switch
    {
        AppStatus.Shortlisted => ("Postulación preseleccionada",
            $"{app.CompanyName} preseleccionó tu postulación a '{app.PositionTitle}'."),
        AppStatus.Interview => ("Citado a entrevista",
            $"{app.CompanyName} te citó a entrevista para '{app.PositionTitle}'."),
        AppStatus.Selected => ("¡Fuiste seleccionado!",
            $"{app.CompanyName} te seleccionó para '{app.PositionTitle}'. Pronto recibirás la oferta formal."),
        AppStatus.Rejected => ("Postulación no seleccionada",
            $"{app.CompanyName} no continuó con tu postulación a '{app.PositionTitle}'."),
        _ => ("Postulación actualizada", $"Tu postulación a '{app.PositionTitle}' cambió de estado.")
    };
}