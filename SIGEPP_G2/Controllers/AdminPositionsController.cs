using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Positions;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route(("api/admin/positions"))]
[Authorize(Roles = AppConstants.Roles.Admin)]

public class AdminPositionsController(IPositionService positionService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult<List<PositionDto>> Getall(
        [FromQuery] string? status,
        [FromQuery] string? career,
        [FromQuery] string? companyId,
        [FromQuery] string? view) =>
        Ok(await positionService.GetForAdminAsync(status, career, companyId, view));

    [HttpPost("{id}/publish")]
    public async Task<IActionResult<PositionDto>> Publish(string id) =>
        Ok(await positionService.PublishAsync(id, User.GetUserId()));
    
    [HttpPost("{id}/reject")]
    public async Task<ActionResult<PositionDto>> Reject(string id, RejectPositionRequets requets) =>
        Ok(await positionService.RejectAsync(id, requets?.Reason, User.GetUserId()));

    [HttpPost("{id}/suspend")]
    public async Task<ActionResult<PositionDto>> Suspend(string id, PositionActionRequest? request) =>
        Ok(await positionService.SuspendAsync(id, request?.Commet, User.GetUserId()));
    
    [HttpPost("{id}/close")]
    public async Task<ActionResult<PositionDtos>> Close(string id, PositionActionRequest? request) =>
        Ok(await positionService.CloseByAdminAsyns(id, request?.Commet, User.GetUserId()));
}