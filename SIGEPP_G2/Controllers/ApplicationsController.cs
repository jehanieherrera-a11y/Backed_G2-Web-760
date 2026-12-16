using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Applications;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController(IApplicationService applicationService) : ControllerBase
{
    [HttpPost] [Authorize(Roles = AppConstants.Roles.Student)] [Consumes("multipart/form-data")]

    public async Task<IActionResult> Apply([FromForm] ApplyRequest request)
    {
        var created = await applicationService.ApplyAsync(User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, created);
    }
    
    [HttpGet("mine")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<List<ApplicationDto>>> GetMine() =>
        Ok(await applicationService.GetMineAsync(User.GetUserId()));
    
    [HttpPost("{id}/withdraw")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<ApplicationDto>> Withdraw(string id) =>
        Ok(await applicationService.WithdrawAsync(User.GetUserId(), id));
    
    [HttpPost("{id}/accept")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<AcceptOfferResult>> Accept(string id) =>
        Ok(await applicationService.AcceptOfferAsync(User.GetUserId(), id));
    
    [HttpPost("{id}/decline")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<ApplicationDto>> Decline(string id) =>
        Ok(await applicationService.DeclineOfferAsync(User.GetUserId(), id));
    
    [HttpGet("position/{positionId}")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<List<ApplicationDto>>> GetbyPosition(string positionId, [FromQuery] string? status) =>
        Ok(await applicationService.GetByPositionAsync(RequireCompanyId(), positionId, status));
    
    [HttpPatch("{id}/status")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<ApplicationDto>> ChangeStatus(string id, UpdateApplicationStatusRequest request) =>
        Ok(await applicationService.ChangeStatusAsync(RequireCompanyId(), User.GetUserId(), id, request));

    [HttpPost("{id}/offer")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<ApplicationDto>> SendOffer(string id) =>
        Ok(await applicationService.SendOfferAsync(RequireCompanyId(), User.GetUserId(), id));
    
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<ApplicationDto>> GetById(string id) =>
        Ok(await applicationService.GetDetailAsync(id, User.GetUserId(), User.GetRole(), User.GetCompanyId()));

    private string RequireCompanyId() =>
        User.GetCompanyId() ?? throw AppException.Forbidden("Tu usuario no está asociado a una empresa.");
}