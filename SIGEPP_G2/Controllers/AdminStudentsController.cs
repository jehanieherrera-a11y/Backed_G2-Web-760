using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Common;
using SIGEPP_G2.DTOs.Students;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/admin/students")]
[Authorize(Roles = AppConstants.Roles.Admin)]
public class AdminStudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<StudentDto>>> GetAll(
        [FromQuery] string? career,
        [FromQuery] bool? enabled,
        [FromQuery] bool? isActive,
        [FromQuery] string? search) =>
        Ok(await studentService.GetAllAsync(career, enabled, isActive, search));
    
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetById(string id) =>
        Ok(await studentService.GetByIdAsync(id));

    [HttpPut("{id}")]
    public async Task<ActionResult<StudentDto>> Update(string id, UpdateStudentRequest request) =>
        Ok(await studentService.UpdateAsync(id, request));
    
    [HttpPatch("{id}/enabled")]
    public async Task<ActionResult<StudentDto>> SetEnabled(string id, SetEnabledRequest request) =>
        Ok(await studentService.SetEnabledAsync(id, request.Enabled));

    [HttpPatch("{id}/active")]
    public async Task<ActionResult<StudentDto>> SetActive(string id, SetActiveRequest request) =>
        Ok(await studentService.SetActiveAsync(id, request.IsActive));
}