using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Companies;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/companies")]
[Authorize(Roles = AppConstants.Roles.Company)]
public class CompaniesController(ICompanyService companyService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<CompanyDto>> GetMine()
    {
        var companyId = User.GetCompanyId()
                        ?? throw AppException.Forbidden("Tu usuario no está asociado a una empresa.");
        return Ok(await companyService.GetByIdAsync(companyId));
    }
}

    
