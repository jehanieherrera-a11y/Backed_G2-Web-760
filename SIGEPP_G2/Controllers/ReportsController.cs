using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Reports;
using SIGEPP_G2.Services;
 
namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = AppConstants.Roles.Admin)]

    
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardReport>> Dashboard([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetDashboardAsync(filter));
    
    [HttpGet("summary")]
    public async Task<ActionResult<SummaryReport>> Summary([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetSummaryAsync(filter));
    
    [HttpGet("positions-by-career")]
    public async Task<ActionResult<List<CareerPositionStat>>> PositionsByCareer([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetPositionsByCareerAsync(filter));
    
    [HttpGet("students-by-status")]
    public async Task<ActionResult<List<CategoryCount>>> StudentsByStatus([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetStudentsByStatusAsync(filter));
    
    [HttpGet("applications-by-status")]
    public async Task<ActionResult<List<CategoryCount>>> ApplicationsByStatus([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetApplicationsByStatusAsync(filter));

    [HttpGet("trends")]
    public async Task<ActionResult<TrendReport>> Trends([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetTrendsAsync(filter));
    
    [HttpGet("placement-by-career")]
    public async Task<ActionResult<List<PlacementRow>>> PlacementByCareer([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetPlacementByCareerAsync(filter));
    
    [HttpGet("companies")]
    public async Task<ActionResult<List<CompanyRow>>> Companies([FromQuery] ReportFilter filter) =>
        Ok(await reportService.GetCompaniesAsync(filter));
 
}