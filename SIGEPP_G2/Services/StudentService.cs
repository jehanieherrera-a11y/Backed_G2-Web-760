using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Students;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class StudentService(
    IFirestoreRepository<AppUser> users,
    ICareerService careerService) : IStudentService
{
    public async Task<List<StudentDto>> GetAllAsync(string? career, bool? enabled, bool? isActive, string? search)
    {
        // Se consulta por rol en Firestore y el resto de filtros se aplican en memoria
        // (el volumen de estudiantes de una universidad lo permite y evita índices compuestos).
        var students = await users.QueryAsync(c => c.WhereEqualTo("Role", AppConstants.Roles.Student));

        IEnumerable<AppUser> query = students;

        if (!string.IsNullOrWhiteSpace(career))
            query = query.Where(s => string.Equals(s.Career, career.Trim(), StringComparison.OrdinalIgnoreCase));

        if (enabled.HasValue)
            query = query.Where(s => s.IsEnabledForInternship == enabled.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                s.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (s.AccountNumber?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        return query
            .OrderBy(s => s.FullName, StringComparer.CurrentCultureIgnoreCase)
            .Select(StudentDto.From)
            .ToList();
    }

    public async Task<StudentDto> GetByIdAsync(string id) =>
        StudentDto.From(await GetStudentOrThrowAsync(id));

    public async Task<StudentDto> UpdateAsync(string id, UpdateStudentRequest request)
    {
        var student = await GetStudentOrThrowAsync(id);

        var career = await careerService.FindActiveByNameAsync(request.Career)
                     ?? throw AppException.BadRequest("La carrera no existe o no está activa.", "invalid_career");

        student.FullName = request.FullName.Trim();
        student.Career = career.Name;
        student.AccountNumber = request.AccountNumber.Trim();
        student.Phone = request.Phone?.Trim();
        student.UpdatedAt = DateTime.UtcNow;

        await users.SetAsync(id, student);
        return StudentDto.From(student);
    }
    public async Task<StudentDto> SetEnabledAsync(string id, bool enabled)
    {
        var student = await GetStudentOrThrowAsync(id);

        if (enabled)
        {
            if (!student.IsActive)
                throw AppException.Conflict("No se puede habilitar a un estudiante desactivado.", "student_inactive");

            if (string.IsNullOrWhiteSpace(student.AccountNumber))
                throw AppException.BadRequest("El estudiante no tiene número de cuenta.", "missing_account");

            if (string.IsNullOrWhiteSpace(student.Career) ||
                await careerService.FindActiveByNameAsync(student.Career) is null)
                throw AppException.BadRequest("La carrera del estudiante no es válida. Edítala antes de habilitar.", "invalid_career");
        }

        student.IsEnabledForInternship = enabled;
        student.UpdatedAt = DateTime.UtcNow;

        await users.SetAsync(id, student);
        return StudentDto.From(student);
    }

    public async Task<StudentDto> SetActiveAsync(string id, bool isActive)
    {
        var student = await GetStudentOrThrowAsync(id);

        student.IsActive = isActive;
        if (!isActive) student.IsEnabledForInternship = false; // un estudiante desactivado no puede postular
        student.UpdatedAt = DateTime.UtcNow;

        await users.SetAsync(id, student);
        return StudentDto.From(student);
    }

    private async Task<AppUser> GetStudentOrThrowAsync(string id)
    {
        var user = await users.GetByIdAsync(id);
        if (user is null || user.Role != AppConstants.Roles.Student)
            throw AppException.NotFound("El estudiante no existe.");
        return user;
    }
}

}