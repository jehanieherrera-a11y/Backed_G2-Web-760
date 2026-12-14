using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Companies;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class CompanyService(
    FirebaseService firebase,
    IFirestoreRepository<Company> companies,
    IFirestoreRepository<AppUser> users,
    IFirestoreRepository<Position> positions) : ICompanyService
{
    private static readonly string[] ValidStatuses =
    {
        AppConstants.CompanyStatus.Pending,
        AppConstants.CompanyStatus.Approved,
        AppConstants.CompanyStatus.Rejected
    };
    
    public async Task<List<CompanyDto>> GetAllAsync(string? approvalStatus)
    {
        List<Company> list;

        if (string.IsNullOrWhiteSpace(approvalStatus))
        {
            list = await companies.GetAllAsync();
        }
        else
        {
            if (!ValidStatuses.Contains(approvalStatus))
                throw AppException.BadRequest(
                    $"Estado inválido. Valores permitidos: {string.Join(", ", ValidStatuses)}.");

            list = await companies.QueryAsync(c => c.WhereEqualTo("ApprovalStatus", approvalStatus));
        }

        return list.OrderByDescending(c => c.CreatedAt).Select(CompanyDto.From).ToList();
    }
   
    public async Task<CompanyDto> GetByIdAsync(string id) =>
        CompanyDto.From(await GetOrThrowAsync(id));

    public async Task<CompanyDto> UpdateAsync(string id, UpdateCompanyRequest request)
    {
        var company = await GetOrThrowAsync(id);

        var newName = request.Name.Trim();
        var nameChanged = !string.Equals(company.Name, newName, StringComparison.Ordinal);

        company.Name = newName;
        company.ContactName = request.ContactName.Trim();
        company.Phone = request.Phone.Trim();
        company.Address = request.Address.Trim();
        company.City = request.City.Trim();
        company.Description = request.Description?.Trim();
        company.UpdatedAt = DateTime.UtcNow;

        await companies.SetAsync(id, company);
        
        if (nameChanged)
            await SyncPositionCompanyNameAsync(id, newName);

        return CompanyDto.From(company);
    }
    
    public async Task<CompanyDto> ApproveAsync(string id, string adminId)
    {
        var company = await GetOrThrowAsync(id);

        if (company.ApprovalStatus == AppConstants.CompanyStatus.Approved)
            throw AppException.Conflict("La empresa ya está aprobada.", "already_approved");

        var now = DateTime.UtcNow;
        company.ApprovalStatus = AppConstants.CompanyStatus.Approved;
        company.ApprovedBy = adminId;
        company.ApprovedAt = now;
        company.RejectionReason = null;
        company.UpdatedAt = now;

        await companies.SetAsync(id, company);
        return CompanyDto.From(company);
    }
    
    public async Task<CompanyDto> RejectAsync(string id, string reason, string adminId)
    {
        var company = await GetOrThrowAsync(id);

        if (company.ApprovalStatus != AppConstants.CompanyStatus.Pending)
            throw AppException.Conflict("Solo se pueden rechazar empresas pendientes de aprobación.", "not_pending");

        var now = DateTime.UtcNow;
        company.ApprovalStatus = AppConstants.CompanyStatus.Rejected;
        company.ApprovedBy = adminId;
        company.ApprovedAt = now;
        company.RejectionReason = reason.Trim();
        company.UpdatedAt = now;

        await companies.SetAsync(id, company);
        return CompanyDto.From(company);
    }
    
    public async Task<CompanyDto> SetActiveAsync(string id, bool isActive)
    {
        var company = await GetOrThrowAsync(id);
        var now = DateTime.UtcNow;

        company.IsActive = isActive;
        company.UpdatedAt = now;

        var batch = firebase.Db.StartBatch();
        batch.Set(companies.DocumentRef(id), company);

        var owner = await users.GetByIdAsync(company.OwnerUserId);
        if (owner is not null)
        {
            batch.Update(users.DocumentRef(owner.Id), new Dictionary<string, object>
            {
                ["IsActive"] = isActive,
                ["UpdatedAt"] = now
            });
        }

        await batch.CommitAsync();

        if (!isActive)
            await SuspendPublishedPositionsAsync(id, now);

        return CompanyDto.From(company);
    }
    
    private async Task SyncPositionCompanyNameAsync(string companyId, string newName)
    {
        var list = await positions.QueryAsync(c => c.WhereEqualTo("CompanyId", companyId));

        foreach (var chunk in list.Chunk(400))
        {
            var batch = firebase.Db.StartBatch();
            foreach (var position in chunk)
                batch.Update(positions.DocumentRef(position.Id),
                    new Dictionary<string, object> { ["CompanyName"] = newName });
            await batch.CommitAsync();
        }
    }
    
    private async Task SuspendPublishedPositionsAsync(string companyId, DateTime now)
    {
        var list = await positions.QueryAsync(c => c
            .WhereEqualTo("CompanyId", companyId)
            .WhereEqualTo("Status", AppConstants.PositionStatus.Published));

        foreach (var chunk in list.Chunk(400))
        {
            var batch = firebase.Db.StartBatch();
            foreach (var position in chunk)
            {
                position.Status = AppConstants.PositionStatus.Suspended;
                position.UpdatedAt = now;
                position.StatusHistory.Add(new StatusChange
                {
                    Status = AppConstants.PositionStatus.Suspended,
                    ChangedBy = "system",
                    ChangedAt = now,
                    Comment = "Empresa desactivada"
                });
                batch.Set(positions.DocumentRef(position.Id), position);
            }
            await batch.CommitAsync();
        }
    }
    
    private async Task<Company> GetOrThrowAsync(string id) =>
        await companies.GetByIdAsync(id) ?? throw AppException.NotFound("La empresa no existe.");
}