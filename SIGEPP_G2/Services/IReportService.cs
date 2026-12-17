using SIGEPP_G2.DTOs.Reports;

namespace SIGEPP_G2.Services;

public interface IReportService
{
    Task<DashboardReport> GetDashboardAsync(ReportFilter filter);
    Task<SummaryReport> GetSummaryAsync(ReportFilter filter);
    Task<List<CareerPositionStat>> GetPositionsByCareerAsync(ReportFilter filter);
    Task<List<CategoryCount>> GetStudentsByStatusAsync(ReportFilter filter);
    Task<List<CategoryCount>> GetApplicationsByStatusAsync(ReportFilter filter);
    Task<TrendReport> GetTrendsAsync(ReportFilter filter);
    Task<List<PlacementRow>> GetPlacementByCareerAsync(ReportFilter filter);
    Task<List<CompanyRow>> GetCompaniesAsync(ReportFilter filter);
}
