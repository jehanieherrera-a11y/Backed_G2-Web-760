using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Common;
using SIGEPP_G2.DTOs.Companies;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/admin/companies")]
[Authorize(Roles = AppConstants.Roles.Admin)]
public class AdminCompaniesController(ICompanyService companyService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CompanyDto>>> GetAll([FromQuery] string? status) =>
        Ok(await companyService.GetAllAsync(status));

    [HttpGet("{id}")]
    
    public async Task<ActionResult<CompanyDto>> GetById(string id) =>
        Ok(await companyService.GetByIdAsync(id));

    [HttpPut("{id}")]
    public async Task<ActionResult<CompanyDto>> Update(string id, UpdateCompanyRequest request) =>
        Ok(await companyService.UpdateAsync(id, request));

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<CompanyDto>> Approve(string id) =>
        Ok(await companyService.ApproveAsync(id, User.GetUserId()));

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<CompanyDto>> Reject(string id, RejectCompanyRequest request) =>
        Ok(await companyService.RejectAsync(id, request.Reason, User.GetUserId()));
    
    [HttpPatch("{id}/active")]
    public async Task<ActionResult<CompanyDto>> SetActive(string id, SetActiveRequest request) =>
        Ok(await companyService.SetActiveAsync(id, request.IsActive));
}