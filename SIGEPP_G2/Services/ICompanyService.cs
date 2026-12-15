using SIGEPP_G2.DTOs.Companies;

namespace SIGEPP_G2.Services;

public interface ICompanyService
{
    Task<List<CompanyDto>> GetAllAsync(string? approvalStatus);
    Task<CompanyDto> GetByIdAsync(string id);
    Task<CompanyDto> UpdateAsync(string id, UpdateCompanyRequest request);
    Task<CompanyDto> ApproveAsync(string id, string adminId);
    Task<CompanyDto> RejectAsync(string id, string reason, string adminId);
    Task<CompanyDto> SetActiveAsync(string id, bool isActive);
    
}