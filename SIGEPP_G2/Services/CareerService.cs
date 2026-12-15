using SIGEPP_G2.DTOs.Careers;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class CareerService(IFirestoreRepository<Career> careers) : ICareerService
{
   public async Task<List<CareerDto>> GetAllAsync(bool includeInactive)
    {
        var all = await careers.GetAllAsync();
        return all
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase)
            .Select(CareerDto.From)
            .ToList();
    }

    public async Task<CareerDto> CreateAsync(SaveCareerRequest request)
    {
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name, exceptId: null);

        var career = new Career { Name = name, RequiredHours = request.RequiredHours };
        career.Id = await careers.AddAsync(career);
        return CareerDto.From(career);
    }

    public async Task<CareerDto> UpdateAsync(string id, SaveCareerRequest request)
    {
        var career = await GetOrThrowAsync(id);
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name, exceptId: id);
        
        career.Name = name;
        career.RequiredHours = request.RequiredHours;
        career.UpdatedAt = DateTime.UtcNow;

        await careers.SetAsync(id, career);
        return CareerDto.From(career);
    }

    public async Task<CareerDto> SetActiveAsync(string id, bool isActive)
    {
        var career = await GetOrThrowAsync(id);
        career.IsActive = isActive;
        career.UpdatedAt = DateTime.UtcNow;
        await careers.SetAsync(id, career);
        return CareerDto.From(career);
    }

    public async Task<Career?> FindActiveByNameAsync(string name)
    {
        var all = await careers.GetAllAsync();
        return all.FirstOrDefault(c =>
            c.IsActive && string.Equals(c.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private async Task<Career> GetOrThrowAsync(string id) =>
        await careers.GetByIdAsync(id) ?? throw AppException.NotFound("La carrera no existe.");

    private async Task EnsureNameIsUniqueAsync(string name, string? exceptId)
    {
        var all = await careers.GetAllAsync();
        if (all.Any(c => c.Id != exceptId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw AppException.Conflict("Ya existe una carrera con ese nombre.", "career_exists");
    }
}
