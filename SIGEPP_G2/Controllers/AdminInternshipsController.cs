using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Internships;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/admin/internships")]
[Authorize(Roles = AppConstants.Roles.Admin)]
public class AdminInternshipsController(IInternshipService internshipService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<InternshipDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? career,
        [FromQuery] string? companyId) =>
        Ok(await internshipService.GetForAdminAsync(status, career, companyId));

    [HttpPost("{id}/close")]
    public async Task<ActionResult<InternshipDto>> Close(string id) =>
        Ok(await internshipService.CloseAsync(User.GetUserId(), id));
}
