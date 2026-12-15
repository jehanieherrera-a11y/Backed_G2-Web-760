using SIGEPP_G2.DTOs.Careers;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public interface ICareerService
{
    Task<List<CareerDto>> GetAllAsync(bool includeInactive);
    Task<CareerDto> CreateAsync(SaveCareerRequest request);
    Task<CareerDto> UpdateAsync(string id, SaveCareerRequest request);
    Task<CareerDto> SetActiveAsync(string id, bool isActive);

    Task<Career?> FindActiveByNameAsync(string name);
}