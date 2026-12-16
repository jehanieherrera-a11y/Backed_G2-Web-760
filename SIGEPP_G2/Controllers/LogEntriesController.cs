using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.LogEntries;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/log-entries")]
public class LogEntriesController(ILogEntryService logEntryService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<IActionResult> Create(CreateLogEntryRequest request)
    {
        var created = await logEntryService.CreateAsync(User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<LogEntryDto>> Update(string id, SaveLogEntryRequest request) =>
        Ok(await logEntryService.UpdateAsync(User.GetUserId(), id, request));

    [HttpDelete("{id}")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<IActionResult> Delete(string id)
    {
        await logEntryService.DeleteAsync(User.GetUserId(), id);
        return NoContent();
    }
    
    [HttpGet("internship/{internshipId}")]
    [Authorize]
    public async Task<ActionResult<List<LogEntryDto>>> GetByInternship(string internshipId, [FromQuery] string? status) =>
        Ok(await logEntryService.GetByInternshipAsync(
            internshipId, User.GetUserId(), User.GetRole(), User.GetCompanyId(), status));
            
    [HttpPost("{id}/review")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<LogEntryDto>> Review(string id, ReviewLogEntryRequest request)
    {
        var companyId = User.GetCompanyId()
                        ?? throw AppException.Forbidden("Tu usuario no está asociado a una empresa.");
        return Ok(await logEntryService.ReviewAsync(companyId, User.GetUserId(), id, request));
    }
}