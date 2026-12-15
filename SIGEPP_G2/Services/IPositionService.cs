using SIGEPP_G2.DTOs.Positions;

namespace SIGEPP_G2.Services;

public interface IPositionService
{
    Task<PositionDto> CreateAsync(string companyId, string userId, SavePositionRequest request);
    Task<List<PositionDto>> GetByCompanyAsync(string companyId, string? status);
    Task<PositionDto> UpdateAsync(string companyId, string userId, string id, SavePositionRequest request);
    Task<PositionDto> CloseByCompanyAsync(string companyId, string userId, string id);
    
    Task<List<PositionDto>> SearchForStudentAsync(string studentId, string? modality, string? location, string? search);
    
    Task<PositionDto> GetForUserAsync(string id, string userId, string role, string? companyId);
    
    Task<List<PositionDto>> GetForAdminAsync(string? status, string? career, string? companyId, string? view);
    
    Task<PositionDto> PublishAsync(string id, string adminId);
    Task<PositionDto> RejectAsync(string id, string reason, string adminId);
    Task<PositionDto> SuspendAsync(string id, string? comment, string adminId);
    Task<PositionDto> CloseByAdminAsync(string id, string? comment, string adminId);
}