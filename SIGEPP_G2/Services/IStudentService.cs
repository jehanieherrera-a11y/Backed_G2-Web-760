using SIGEPP_G2.DTOs.Students;

namespace SIGEPP_G2.Services;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync(string? career, bool? enabled, bool? isActive, string? search);
    Task<StudentDto> GetByIdAsync(string id);
    Task<StudentDto> UpdateAsync(string id, UpdateStudentRequest request);
    Task<StudentDto> SetEnabledAsync(string id, bool enabled);
    Task<StudentDto> SetActiveAsync(string id, bool isActive);
}