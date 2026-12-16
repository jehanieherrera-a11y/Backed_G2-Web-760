using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Internships;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/internships")]
public class InternshipsController(IInternshipService internshipService) : ControllerBase
{
    [HttpGet("mine")]
    [Authorize(Roles = AppConstants.Roles.Student)]
    public async Task<ActionResult<List<InternshipDto>>> GetMine() =>
        Ok(await internshipService.GetMineAsync(User.GetUserId()));
        
    [HttpGet("company")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<List<InternshipDto>>> GetByCompany([FromQuery] string? status) =>
        Ok(await internshipService.GetByCompanyAsync(RequireCompanyId(), status));

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<InternshipDto>> GetById(string id) =>
        Ok(await internshipService.GetDetailAsync(id, User.GetUserId(), User.GetRole(), User.GetCompanyId()));
        
    [HttpPost("{id}/evaluation")]
    [Authorize(Roles = AppConstants.Roles.Company)]
    public async Task<ActionResult<InternshipDto>> SaveEvaluation(string id, SaveFinalEvaluationRequest request) =>
        Ok(await internshipService.SaveEvaluationAsync(RequireCompanyId(), User.GetUserId(), id, request));
        
    [HttpGet("{id}/certificate")]
    [Authorize]
    public async Task<ActionResult<CertificateDto>> GetCertificate(string id) =>
        Ok(await internshipService.GetCertificateAsync(id, User.GetUserId(), User.GetRole(), User.GetCompanyId()));

    private string RequireCompanyId() =>
        User.GetCompanyId() ?? throw AppException.Forbidden("Tu usuario no está asociado a una empresa.");
}
