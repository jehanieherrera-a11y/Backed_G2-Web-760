using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Careers;
using SIGEPP_G2.DTOs.Common;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/careers")]

public class CareersController(ICareerService careerService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CareerDto>>> GetAll([FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole(AppConstants.Roles.Admin))
            throw AppException.Forbidden("Solo el administrador puede ver carreras inactivas.");

        return Ok(await careerService.GetAllAsync(includeInactive));
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.Roles.Admin)]
    public async Task<IActionResult> Create(SaveCareerRequest request)
    {
        var created = await careerService.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = AppConstants.Roles.Admin)]
    public async Task<ActionResult<CareerDto>> Update(string id, SaveCareerRequest request) =>
        Ok(await careerService.UpdateAsync(id, request));

    [HttpPatch("{id}/active")]
    [Authorize(Roles = AppConstants.Roles.Admin)]
    public async Task<ActionResult<CareerDto>> SetActive(string id, SetActiveRequest request) =>
        Ok(await careerService.SetActiveAsync(id, request.IsActive));
}
 