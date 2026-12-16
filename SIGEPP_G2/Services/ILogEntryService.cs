using SIGEPP_G2.DTOs.LogEntries;

namespace SIGEPP_G2.Services;

public interface ILogEntryService
{
    Task<LogEntryDto> CreateAsync(string studentId, CreateLogEntryRequest request);
    Task<LogEntryDto> UpdateAsync(string studentId, string id, SaveLogEntryRequest request);
    Task DeleteAsync(string studentId, string id);
    Task<List<LogEntryDto>> GetByInternshipAsync(string internshipId, string userId, string role, string? companyId, string? status);
    Task<LogEntryDto> ReviewAsync(string companyId, string userId, string id, ReviewLogEntryRequest request);
}