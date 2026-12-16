using SIGEPP_G2.DTOs.Applications;

namespace SIGEPP_G2.Services;

public interface IApplicationService
{
    Task<ApplicationDto> ApplyAsync(string studentId, ApplyRequest request);
    Task<List<ApplicationDto>> GetMineAsync(string studentId);
    Task<ApplicationDto> WithdrawAsync(string studentId, string id);
    Task<AcceptOfferResult> AcceptOfferAsync(string studentId, string id);
    Task<ApplicationDto> DeclineOfferAsync(string studentId, string id);
    
    Task<List<ApplicationDto>> GetByPositionAsync(string companyId, string positionId, string? status);
    Task<ApplicationDto> ChangeStatusAsync(string companyId, string userId, string id, UpdateApplicationStatusRequest request);
    Task<ApplicationDto> SendOfferAsync(string companyId, string userId, string id);
     
    Task<ApplicationDto> GetDetailAsync(string id, string userId, string role, string? companyId);
}