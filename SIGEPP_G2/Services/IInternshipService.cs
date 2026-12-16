using SIGEPP_G2.DTOs.Internships;

namespace SIGEPP_G2.Services;

public interface IInternshipService
{
    Task<List<InternshipDto>> GetMineAsync(string studentId);
    Task<List<InternshipDto>> GetByCompanyAsync(string companyId, string? status);
    Task<List<InternshipDto>> GetForAdminAsync(string? status, string? career, string? companyId);
    Task<InternshipDto> GetDetailAsync(string id, string userId, string role, string? companyId);

    Task<InternshipDto> SaveEvaluationAsync(string companyId, string userId, string id, SaveFinalEvaluationRequest request);
    Task<InternshipDto> CloseAsync(string adminId, string id);
    Task<CertificateDto> GetCertificateAsync(string id, string userId, string role, string? companyId);
}