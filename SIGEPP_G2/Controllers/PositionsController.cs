using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Positions;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;  

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/positions")]
public class PositionsController(IPositionService positionService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<List<PositionDto>>> Search(
        [FromQuery] string? modality,
        [FromQuery] string? location,
        [FromQuery] string? search) =>
        Ok(await positionService.SearchForStudentAsync(User.GetUserId(), modality, location, search));

    [HttpGet("mine")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<List<PositionDto>>> GetMine([FromQuery] string? status) =>
        Ok(await positionService.GetByCompanyAsync(RequireCompanyId(), status));

    [HttpPost]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<IActionResult> Create(SavePositionRequest request)
    {
        var created = await positionService.CreateAsync(RequireCompanyId(), User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, created);
    }
    
    [HttpPut("{id}")]
    [Authorize(Roles =AppConstants.Roles.Company)]
    public async Task<ActionResult<PositionDto>> Update(string id, SavePositionRequest request) =>
        Ok(await positionService.UpdateAsync(RequireCompanyId(), User.GetUserId(), id, request));

    [HttpPost("{id}/close")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<PositionDto>> Close(string id) =>
        Ok(await positionService.CloseByCompanyAsync(RequireCompanyId(), User.GetUserId(), id));
    
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<PositionDto>> GetById(string id) =>
        Ok(await positionService.GetForUserAsync(id, User.GetUserId(), User.GetRole(), User.GetCompanyId()));

    private string RequireCompanyId() =>
        User.GetCompanyId() ?? throw AppException.Forbidden("Tu Usuario no esta asociado a una empresa.");
}