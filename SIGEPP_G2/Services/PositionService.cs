using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Positions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class PositionService(
    FirebaseService firebase,
    IFirestoreRepository<Position> positions,
    IFirestoreRepository<Company> companies,
    IFirestoreRepository<AppUser> users,
    IFirestoreRepository<JobApplication> applications,
    INotificationService notifications,
    ICareerService careerService) : IPositionService
{
    private static readonly string[] ValidStatuses =
    {
        AppConstants.PositionStatus.InReview,
        AppConstants.PositionStatus.Published,
        AppConstants.PositionStatus.Closed,
        AppConstants.PositionStatus.Suspended,
        AppConstants.PositionStatus.Rejected
    };
    
    private static readonly string[] ValidViews = { "open", "filled", "noApplicants" };
    
    public async Task<PositionDto> CreateAsync(string companyId, string userId, SavePositionRequest request)
    {
        var company = await EnsureCompanyCanOperateAsync(companyId);
        var career = await ResolveCareerAsync(request.Career);
        var modality = NormalizeModality(request.Modality);

        var position = new Position
        {
            CompanyId = company.Id,
            CompanyName = company.Name,
            Title = request.Title.Trim(),
            Career = career,
            TotalSlots = request.TotalSlots,
            FilledSlots = 0,
            Modality = modality,
            Location = request.Location.Trim(),
            Schedule = request.Schedule.Trim(),
            DurationWeeks = request.DurationWeeks,
            Functions = request.Functions.Trim()
        };
        
        SetStatus(position, AppConstants.PositionStatus.InReview, userId, "Plaza enviada a revisión");

        position.Id = await positions.AddAsync(position);
        return PositionDto.From(position);
    }
    public async Task<List<PositionDto>> GetByCompanyAsync(string companyId, string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ValidStatuses.Contains(status))
            throw AppException.BadRequest($"Estado inválido. Valores permitidos: {string.Join(", ", ValidStatuses)}.");

        var list = await positions.QueryAsync(c => c.WhereEqualTo("CompanyId", companyId));

        return list
            .Where(p => string.IsNullOrWhiteSpace(status) || p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .Select(PositionDto.From)
            .ToList();
    }
    
    public async Task<PositionDto> UpdateAsync(string companyId, string userId, string id, SavePositionRequest request)
    {
        await EnsureCompanyCanOperateAsync(companyId);
        var position = await GetOwnedAsync(companyId, id);

        if (position.FilledSlots > 0)
            throw AppException.Conflict("No se puede editar una plaza que ya tiene practicantes en curso.", "position_has_interns");

        string[] editable =
        {
            AppConstants.PositionStatus.InReview,
            AppConstants.PositionStatus.Rejected,
            AppConstants.PositionStatus.Published
        };
        if (!editable.Contains(position.Status))
            throw AppException.Conflict($"No se puede editar una plaza en estado '{position.Status}'.", "position_not_editable");

        position.Career = await ResolveCareerAsync(request.Career);
        position.Modality = NormalizeModality(request.Modality);
        position.Title = request.Title.Trim();
        position.TotalSlots = request.TotalSlots;
        position.Location = request.Location.Trim();
        position.Schedule = request.Schedule.Trim();
        position.DurationWeeks = request.DurationWeeks;
        position.Functions = request.Functions.Trim();
        position.PublishedAt = null;

        SetStatus(position, AppConstants.PositionStatus.InReview, userId, "Plaza editada y reenviada a revisión");

        await positions.SetAsync(id, position);
        return PositionDto.From(position);
    }

    public async Task<PositionDto> CloseByCompanyAsync(string companyId, string userId, string id)
    {
        var position = await GetOwnedAsync(companyId, id);

        if (position.FilledSlots > 0)
            throw AppException.Conflict("No se puede cerrar una plaza que ya tiene practicantes en curso.", "position_has_interns");

        if (position.Status == AppConstants.PositionStatus.Closed)
            throw AppException.Conflict("La plaza ya está cerrada.", "already_closed");

        Close(position, userId, "Cerrada por la empresa");
        await positions.SetAsync(id, position);
        return PositionDto.From(position);
    }
    
    public async Task<List<PositionDto>> SearchForStudentAsync(
        string studentId, string? modality, string? location, string? search)
    {
        var student = await users.GetByIdAsync(studentId)
                      ?? throw AppException.Unauthorized("El usuario ya no existe.");

        if (!student.IsActive)
            throw AppException.Forbidden("Tu cuenta está desactivada.", "account_inactive");

        if (string.IsNullOrWhiteSpace(student.Career))
            return new List<PositionDto>();

        string? normalizedModality = string.IsNullOrWhiteSpace(modality) ? null : NormalizeModality(modality);

        var list = await positions.QueryAsync(c => c
            .WhereEqualTo("Status", AppConstants.PositionStatus.Published)
            .WhereEqualTo("Career", student.Career));
        
        IEnumerable<Position> query = list.Where(p => p.AvailableSlots > 0);

        if (normalizedModality is not null)
            query = query.Where(p => p.Modality == normalizedModality);

        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(p => p.Location.Contains(location.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.CompanyName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Functions.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        
        return query
            .OrderByDescending(p => p.PublishedAt)
            .Select(PositionDto.From)
            .ToList();
    }
    public async Task<PositionDto> GetForUserAsync(string id, string userId, string role, string? companyId)
    {
        var position = await positions.GetByIdAsync(id)
                       ?? throw AppException.NotFound("La plaza no existe.");

        switch (role)
        {
            case AppConstants.Roles.Admin:
                break;

            case AppConstants.Roles.Company:
                if (position.CompanyId != companyId)
                    throw AppException.NotFound("La plaza no existe.");
                break;
            
            case AppConstants.Roles.Student:
                var student = await users.GetByIdAsync(userId)
                              ?? throw AppException.Unauthorized("El usuario ya no existe.");
                if (position.Status != AppConstants.PositionStatus.Published || position.Career != student.Career)
                    throw AppException.NotFound("La plaza no existe.");
                break;

            default:
                throw AppException.Forbidden("Rol no autorizado.");
        }
        return PositionDto.From(position);
    }
    
    public async Task<List<PositionDto>> GetForAdminAsync(string? status, string? career, string? companyId, string? view)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ValidStatuses.Contains(status))
            throw AppException.BadRequest($"Estado inválido. Valores permitidos: {string.Join(", ", ValidStatuses)}.");

        if (!string.IsNullOrWhiteSpace(view) && !ValidViews.Contains(view))
            throw AppException.BadRequest($"Vista inválida. Valores permitidos: {string.Join(", ", ValidViews)}.");

        var list = string.IsNullOrWhiteSpace(status)
            ? await positions.GetAllAsync()
            : await positions.QueryAsync(c => c.WhereEqualTo("Status", status));

        IEnumerable<Position> query = list;

        if (!string.IsNullOrWhiteSpace(career))
            query = query.Where(p => string.Equals(p.Career, career.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(companyId))
            query = query.Where(p => p.CompanyId == companyId);
        
        query = view switch
        {
            "open" => query.Where(p => p.Status == AppConstants.PositionStatus.Published && p.AvailableSlots > 0),
            "filled" => query.Where(p => p.TotalSlots > 0 && p.FilledSlots >= p.TotalSlots),
            "noApplicants" => query.Where(p => p.Status == AppConstants.PositionStatus.Published && p.ApplicationsCount == 0),
            _ => query
        };

        return query.OrderByDescending(p => p.CreatedAt).Select(PositionDto.From).ToList();
    }
    
    public async Task<PositionDto> PublishAsync(string id, string adminId)
        {
            var position = await GetOrThrowAsync(id);
    
            if (position.Status != AppConstants.PositionStatus.InReview &&
                position.Status != AppConstants.PositionStatus.Suspended)
                throw AppException.Conflict(
                    "Solo se pueden publicar plazas en revisión o suspendidas.", "invalid_transition");
    
            if (position.AvailableSlots <= 0)
                throw AppException.Conflict("La plaza no tiene cupos disponibles.", "no_slots");
    
            var company = await companies.GetByIdAsync(position.CompanyId);
            if (company is null || !company.IsActive || company.ApprovalStatus != AppConstants.CompanyStatus.Approved)
                throw AppException.Conflict("La empresa no está aprobada o está desactivada.", "company_not_approved");
    
            SetStatus(position, AppConstants.PositionStatus.Published, adminId, "Plaza publicada");
            position.PublishedAt = DateTime.UtcNow;
            position.ClosedAt = null;
    
            await positions.SetAsync(id, position);
            return PositionDto.From(position);
        }
    public async Task<PositionDto> RejectAsync(string id, string reason, string adminId)
    {
        var position = await GetOrThrowAsync(id);

        if (position.Status != AppConstants.PositionStatus.InReview)
            throw AppException.Conflict("Solo se pueden rechazar plazas en revisión.", "invalid_transition");

        SetStatus(position, AppConstants.PositionStatus.Rejected, adminId, reason.Trim());
        await positions.SetAsync(id, position);
        return PositionDto.From(position);
    }
    
    public async Task<PositionDto> SuspendAsync(string id, string? comment, string adminId)
    {
        var position = await GetOrThrowAsync(id);

        if (position.Status != AppConstants.PositionStatus.Published)
            throw AppException.Conflict("Solo se pueden suspender plazas publicadas.", "invalid_transition");

        SetStatus(position, AppConstants.PositionStatus.Suspended, adminId, comment?.Trim() ?? "Plaza suspendida");
        await positions.SetAsync(id, position);
        return PositionDto.From(position);
    }
    
    public async Task<PositionDto> CloseByAdminAsync(string id, string? comment, string adminId)
    {
        var position = await GetOrThrowAsync(id);

        if (position.Status == AppConstants.PositionStatus.Closed)
            throw AppException.Conflict("La plaza ya está cerrada.", "already_closed");

        Close(position, adminId, comment?.Trim() ?? "Cerrada por la coordinación");
        await positions.SetAsync(id, position);
        return PositionDto.From(position);
    }

    private async Task SaveClosedPositionAsync(Position position)
    {   
        var batch = firebase.Db.StartBatch();
        batch.Set(positions.DocumentRef(position.Id), position);

        var related = await applications.QueryAsync(c => c.WhereEqualTo("PositionId", position.Id));
        foreach (var app in related.Where(a => AppConstants.ApplicationStatus.Active.Contains(a.Status)))
        {
            ApplicationStatusHelper.Apply(app, AppConstants.ApplicationStatus.Cancelled, "system", "La plaza fue cerrada");
            batch.Set(applications.DocumentRef(app.Id), app);

            notifications.AddTo(batch, app.StudentId, AppConstants.NotificationType.ApplicationStatusChanged,
                "Postulación cancelada",
                $"La plaza '{position.Title}' de {position.CompanyName} fue cerrada y tu postulación se canceló.",
                app.Id);
        }

        await batch.CommitAsync();
    }
        
    private static void SetStatus(Position position, string status, string userId, string? comment)
    {
        var now = DateTime.UtcNow;
        position.Status = status;
        position.UpdatedAt = now;
        position.StatusHistory.Add(new StatusChange
        {
            Status = status,
            ChangedBy = userId,
            ChangedAt = now,
            Comment = comment
        });
    }
    
    private static void Close(Position position, string userId, string comment)
    {
        SetStatus(position, AppConstants.PositionStatus.Closed, userId, comment);
        position.ClosedAt = DateTime.UtcNow;
    }

    private async Task<Position> GetOrThrowAsync(string id) =>
        await positions.GetByIdAsync(id) ?? throw AppException.NotFound("La plaza no existe.");
    
    private async Task<Position> GetOwnedAsync(string companyId, string id)
    {
        var position = await positions.GetByIdAsync(id);
        if (position is null || position.CompanyId != companyId)
            throw AppException.NotFound("La plaza no existe.");
        return position;
    }

    private async Task<Company> EnsureCompanyCanOperateAsync(string companyId)
    {
        var company = await companies.GetByIdAsync(companyId)
                      ?? throw AppException.Forbidden("Tu empresa no existe.", "company_not_found");
        
        if (!company.IsActive)
            throw AppException.Forbidden("Tu empresa está desactivada.", "company_inactive");

        if (company.ApprovalStatus != AppConstants.CompanyStatus.Approved)
            throw AppException.Forbidden(
                "Tu empresa aún no ha sido aprobada por la coordinación de prácticas.", "company_not_approved");

        return company;
    }
    
    private async Task<string> ResolveCareerAsync(string careerName)
    {
        var career = await careerService.FindActiveByNameAsync(careerName)
                     ?? throw AppException.BadRequest("La carrera no existe o no está activa.", "invalid_career");
        return career.Name;
    }
    
    private static string NormalizeModality(string modality)
    {
        var value = modality.Trim().ToLowerInvariant();
        if (!AppConstants.Modality.All.Contains(value))
            throw AppException.BadRequest(
                $"Modalidad inválida. Valores permitidos: {string.Join(", ", AppConstants.Modality.All)}.",
                "invalid_modality");
        return value;
    }
}