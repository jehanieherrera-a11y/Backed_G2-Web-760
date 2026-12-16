using Microsoft.Extensions.Caching.Memory;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Reports;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;
using AppStatus = SIGEPP_G2.Constants.AppConstants.ApplicationStatus;
using IntStatus = SIGEPP_G2.Constants.AppConstants.InternshipStatus;
using PosStatus = SIGEPP_G2.Constants.AppConstants.PositionStatus;

namespace SIGEPP_G2.Services;

public class ReportService
{
    IMemoryCache cache,
        IFirestoreRepository<Position> positions,  

    IFirestoreRepository<JobApplication> applications,
        IFirestoreRepository<Internship> internships,

    IFirestoreRepository<AppUser> users,
        IFirestoreRepository<Career> careers,
    IFirestoreRepository<Company> companies) : IReportService
    {

    private const string CacheKey = "reports:dataset";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(10);

    private static readonly Dictionary<string, string> ApplicationLabels = new()
    {
        [AppStatus.Sent] = "Enviadas",
        [AppStatus.Shortlisted] = "Preseleccionadas",
        [AppStatus.Interview] = "En entrevista",
        [AppStatus.Selected] = "Seleccionadas",
        [AppStatus.Accepted] = "Aceptadas",
        [AppStatus.Rejected] = "Rechazadas",
        [AppStatus.OfferDeclined] = "Oferta rechazada",
        [AppStatus.Cancelled] = "Canceladas"
    };

    private sealed record DataSet(
        List<Position> Positions,
        List<JobApplication> Applications,
        List<Internship> Internships,
        List<AppUser> Students,
        List<Career> Careers,
        List<Company> Companies,
        DateTime GeneratedAt);

    private sealed record Scope(
        List<Position> Positions,
        List<JobApplication> Applications,
        List<Internship> Internships,
        List<AppUser> Students,
        DataSet Data,
        ReportFilter Filter);

    private async Task<DataSet> LoadAsync()
    {
        var data = await cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;

            var tPositions = positions.GetAllAsync();
            var tApplications = applications.GetAllAsync();
            var tInternships = internships.GetAllAsync();
            var tStudents = users.QueryAsync(c => c.WhereEqualTo("Role", AppConstants.Roles.Student));
            var tCareers = careers.GetAllAsync();
            var tCompanies = companies.GetAllAsync();

            await Task.WhenAll(tPositions, tApplications, tInternships, tStudents, tCareers, tCompanies);

            return new DataSet(
                await tPositions, await tApplications, await tInternships,
                await tStudents, await tCareers, await tCompanies, DateTime.UtcNow);
        });

        return data!;
    }

    private static Scope BuildScope(DataSet d, ReportFilter f, bool applyPeriod = true)
    {
        var career = f.Career?.Trim();
        var companyId = f.CompanyId?.Trim();
        DateTime? from = applyPeriod ? f.From?.Date : null;
        DateTime? toExclusive = applyPeriod ? f.To?.Date.AddDays(1) : null;

        bool CareerOk(string? value) =>
            string.IsNullOrWhiteSpace(career) || string.Equals(value, career, StringComparison.OrdinalIgnoreCase);

        bool CompanyOk(string? id) =>
            string.IsNullOrWhiteSpace(companyId) || id == companyId;

        bool InPeriod(DateTime value) =>
            (from is null || value >= from) && (toExclusive is null || value < toExclusive);

        return new Scope(
            d.Positions.Where(p => CareerOk(p.Career) && CompanyOk(p.CompanyId) && InPeriod(p.CreatedAt)).ToList(),
            d.Applications.Where(a => CareerOk(a.Career) && CompanyOk(a.CompanyId) && InPeriod(a.CreatedAt)).ToList(),
            d.Internships.Where(i => CareerOk(i.Career) && CompanyOk(i.CompanyId) && InPeriod(i.StartDate)).ToList(),
            d.Students.Where(s => CareerOk(s.Career)).ToList(),
            d, f);
    }

    private static void ValidateFilter(ReportFilter f)
    {
        f.Granularity = string.IsNullOrWhiteSpace(f.Granularity) ? "week" : f.Granularity.Trim().ToLowerInvariant();

        if (f.Granularity is not ("week" or "month"))
            throw AppException.BadRequest("granularity debe ser 'week' o 'month'.", "invalid_granularity");

        if (f.From.HasValue && f.To.HasValue && f.From.Value.Date > f.To.Value.Date)
            throw AppException.BadRequest("La fecha 'from' no puede ser posterior a 'to'.", "invalid_period");
    }

    private async Task<Scope> GetScopeAsync(ReportFilter f, bool applyPeriod = true)
    {
        ValidateFilter(f);
        return BuildScope(await LoadAsync(), f, applyPeriod);
    }

    public async Task<SummaryReport> GetSummaryAsync(ReportFilter filter) =>
        BuildSummary(await GetScopeAsync(filter));

    public async Task<List<CareerPositionStat>> GetPositionsByCareerAsync(ReportFilter filter) =>
        BuildPositionsByCareer(await GetScopeAsync(filter));

    public async Task<List<CategoryCount>> GetStudentsByStatusAsync(ReportFilter filter) =>
        BuildStudentsByStatus(await GetScopeAsync(filter));

    public async Task<List<CategoryCount>> GetApplicationsByStatusAsync(ReportFilter filter) =>
        BuildApplicationsByStatus(await GetScopeAsync(filter));

    public async Task<TrendReport> GetTrendsAsync(ReportFilter filter) =>
        BuildTrends(await GetScopeAsync(filter, applyPeriod: false), filter);

    public async Task<List<PlacementRow>> GetPlacementByCareerAsync(ReportFilter filter) =>
        BuildPlacementByCareer(await GetScopeAsync(filter));

    public async Task<List<CompanyRow>> GetCompaniesAsync(ReportFilter filter) =>
        BuildCompanies(await GetScopeAsync(filter));

    public async Task<DashboardReport> GetDashboardAsync(ReportFilter filter)
    {
        var scope = await GetScopeAsync(filter);
        var trendScope = BuildScope(scope.Data, filter, applyPeriod: false);

        return new DashboardReport
        {
            GeneratedAt = scope.Data.GeneratedAt,
            Summary = BuildSummary(scope),
            PositionsByCareer = BuildPositionsByCareer(scope),
            StudentsByStatus = BuildStudentsByStatus(scope),
            ApplicationsByStatus = BuildApplicationsByStatus(scope),
            Trends = BuildTrends(trendScope, filter),
            PlacementByCareer = BuildPlacementByCareer(scope),
            Companies = BuildCompanies(scope)
        };
    }
}
 private static SummaryReport BuildSummary(Scope s)
    {
        var d = s.Data;
        var p = s.Positions;

        var slotPositions = p.Where(x => x.Status is PosStatus.Published or PosStatus.Closed or PosStatus.Suspended).ToList();
        var totalSlots = slotPositions.Sum(x => x.TotalSlots);
        var filledSlots = slotPositions.Sum(x => x.FilledSlots);

        var placedIds = d.Internships
            .Where(i => i.Status != IntStatus.Cancelled)
            .Select(i => i.StudentId)
            .ToHashSet();

        var enabled = s.Students.Where(x => x.IsActive && x.IsEnabledForInternship).ToList();
        var placed = s.Students.Where(x => placedIds.Contains(x.Id)).ToList();
        var unplaced = enabled.Where(x => !placedIds.Contains(x.Id)).ToList();

        var appById = d.Applications.ToDictionary(a => a.Id);
        var activeInternships = s.Internships.Where(i => i.Status != IntStatus.Cancelled).ToList();

        return new SummaryReport
        {
            GeneratedAt = d.GeneratedAt,
            Filters = s.Filter,

            Positions = new PositionsSummary
            {
                Total = p.Count,
                InReview = p.Count(x => x.Status == PosStatus.InReview),
                Published = p.Count(x => x.Status == PosStatus.Published),
                Suspended = p.Count(x => x.Status == PosStatus.Suspended),
                Closed = p.Count(x => x.Status == PosStatus.Closed),
                Rejected = p.Count(x => x.Status == PosStatus.Rejected),
                Occupied = p.Count(x => x.TotalSlots > 0 && x.FilledSlots >= x.TotalSlots),
                Vacant = p.Count(x => x.Status == PosStatus.Published && x.AvailableSlots > 0),
                WithoutApplicants = p.Count(x => x.Status == PosStatus.Published && x.ApplicationsCount == 0)
            },

            Slots = new SlotsSummary
            {
                Total = totalSlots,
                Filled = filledSlots,
                Available = totalSlots - filledSlots,
                FillRate = Pct(filledSlots, totalSlots)
            },

            Students = new StudentsSummary
            {
                Total = s.Students.Count,
                Enabled = enabled.Count,
                NotEnabled = s.Students.Count(x => x.IsActive && !x.IsEnabledForInternship),
                Placed = placed.Count,
                Unplaced = unplaced.Count,
                PlacementRate = Pct(placed.Count, placed.Count + unplaced.Count)
            },

            Applications = new ApplicationsSummary
            {
                Total = s.Applications.Count,
                Active = s.Applications.Count(a => AppStatus.Active.Contains(a.Status)),
                Accepted = s.Applications.Count(a => a.Status == AppStatus.Accepted),
                Rejected = s.Applications.Count(a => a.Status == AppStatus.Rejected),
                Cancelled = s.Applications.Count(a => a.Status == AppStatus.Cancelled)
            },

            Internships = new InternshipsSummary
            {
                Total = s.Internships.Count,
                InProgress = s.Internships.Count(i => i.Status == IntStatus.InProgress),
                Finished = s.Internships.Count(i => i.Status == IntStatus.Finished),
                Cancelled = s.Internships.Count(i => i.Status == IntStatus.Cancelled),
                RequiredHours = activeInternships.Sum(i => (double)i.RequiredHours),
                ValidatedHours = Math.Round(activeInternships.Sum(i => i.ValidatedHours), 2)
            },

            Averages = new AveragesSummary
            {
                DaysToPublish = Average(p
                    .Where(x => x.PublishedAt.HasValue)
                    .Select(x => (x.PublishedAt!.Value - x.CreatedAt).TotalDays)),
                DaysToPlacement = AvgDaysToPlacement(activeInternships, appById),
                InternshipDurationDays = Average(s.Internships
                    .Where(i => i.Status == IntStatus.Finished && i.EndDate.HasValue)
                    .Select(i => (i.EndDate!.Value - i.StartDate).TotalDays))
            }
        };
    }

    private static List<CareerPositionStat> BuildPositionsByCareer(Scope s)
    {
        return CareerNames(s, includeStudents: false)
            .Select(name =>
            {
                var list = s.Positions.Where(p => SameName(p.Career, name)).ToList();
                var slotPositions = list.Where(x => x.Status is PosStatus.Published or PosStatus.Closed or PosStatus.Suspended).ToList();
                var total = slotPositions.Sum(x => x.TotalSlots);
                var filled = slotPositions.Sum(x => x.FilledSlots);

                return new CareerPositionStat
                {
                    Career = name,
                    Positions = list.Count,
                    Published = list.Count(x => x.Status == PosStatus.Published),
                    Occupied = list.Count(x => x.TotalSlots > 0 && x.FilledSlots >= x.TotalSlots),
                    Vacant = list.Count(x => x.Status == PosStatus.Published && x.AvailableSlots > 0),
                    TotalSlots = total,
                    FilledSlots = filled,
                    AvailableSlots = total - filled
                };
            })
            .ToList();
    }
    private static List<CategoryCount> BuildStudentsByStatus(Scope s)
    {
        var byStudent = s.Data.Internships
            .Where(i => i.Status != IntStatus.Cancelled)
            .GroupBy(i => i.StudentId)
            .ToDictionary(g => g.Key, g => g.ToList());

        int inInternship = 0, finished = 0, enabledUnplaced = 0, notEnabled = 0;

        foreach (var student in s.Students.Where(x => x.IsActive))
        {
            if (byStudent.TryGetValue(student.Id, out var list))
            {
                if (list.Any(i => i.Status == IntStatus.InProgress)) inInternship++;
                else finished++;
            }
            else if (student.IsEnabledForInternship) enabledUnplaced++;
            else notEnabled++;
        }

        return new List<CategoryCount>
        {
            new() { Key = "not_enabled", Label = "No habilitados", Count = notEnabled },
            new() { Key = "enabled_unplaced", Label = "Habilitados sin colocar", Count = enabledUnplaced },
            new() { Key = "in_internship", Label = "En práctica", Count = inInternship },
            new() { Key = "finished", Label = "Práctica finalizada", Count = finished }
        };
    }

    private static List<CategoryCount> BuildApplicationsByStatus(Scope s) =>
        ApplicationLabels
            .Select(kv => new CategoryCount
            {
                Key = kv.Key,
                Label = kv.Value,
                Count = s.Applications.Count(a => a.Status == kv.Key)
            })
            .ToList();

    private static TrendReport BuildTrends(Scope s, ReportFilter f)
    {
        var month = f.Granularity == "month";
        var today = DateTime.UtcNow.Date;
 var first = f.From.HasValue
            ? BucketStart(f.From.Value, month)
            : month ? BucketStart(today, true).AddMonths(-11) : BucketStart(today, false).AddDays(-7 * 11);

        var last = f.To.HasValue ? BucketStart(f.To.Value, month) : BucketStart(today, month);

        var maxBuckets = month ? 60 : 104;
        var buckets = new List<DateTime>();
        for (var cur = first; cur <= last; cur = Next(cur, month))
        {
            buckets.Add(cur);
            if (buckets.Count > maxBuckets)
                throw AppException.BadRequest(
                    $"El período es demasiado largo para agrupar por {(month ? "mes" : "semana")} (máximo {maxBuckets}).",
                    "period_too_long");
        }

        Dictionary<DateTime, int> Count(IEnumerable<DateTime> dates) =>
            dates.Select(x => BucketStart(x, month)).GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

        var positionsByBucket = Count(s.Positions.Select(p => p.CreatedAt));
        var applicationsByBucket = Count(s.Applications.Select(a => a.CreatedAt));
        var placementsByBucket = Count(s.Internships.Where(i => i.Status != IntStatus.Cancelled).Select(i => i.StartDate));

        return new TrendReport
        {
            Granularity = f.Granularity,
            From = DateTime.SpecifyKind(first, DateTimeKind.Utc),
            To = DateTime.SpecifyKind(Next(last, month).AddDays(-1), DateTimeKind.Utc),
            Points = buckets.Select(b => new TrendPoint
            {
                Start = DateTime.SpecifyKind(b, DateTimeKind.Utc),
                Label = month ? b.ToString("yyyy-MM") : b.ToString("dd/MM/yyyy"),
                Positions = positionsByBucket.GetValueOrDefault(b),
                Applications = applicationsByBucket.GetValueOrDefault(b),
                Placements = placementsByBucket.GetValueOrDefault(b)
            }).ToList()
        };
    }

    private static List<PlacementRow> BuildPlacementByCareer(Scope s)
    {
        var placedIds = s.Data.Internships
            .Where(i => i.Status != IntStatus.Cancelled)
            .Select(i => i.StudentId)
            .ToHashSet();

        var appById = s.Data.Applications.ToDictionary(a => a.Id);

        return CareerNames(s, includeStudents: true)
            .Select(name =>
            {
                var students = s.Students.Where(x => SameName(x.Career, name)).ToList();
                var enabled = students.Where(x => x.IsActive && x.IsEnabledForInternship).ToList();
                var placed = students.Count(x => placedIds.Contains(x.Id));
                var unplaced = enabled.Count(x => !placedIds.Contains(x.Id));

                var careerPositions = s.Positions.Where(p => SameName(p.Career, name)).ToList();
                var slotPositions = careerPositions
                    .Where(x => x.Status is PosStatus.Published or PosStatus.Closed or PosStatus.Suspended).ToList();
                var totalSlots = slotPositions.Sum(x => x.TotalSlots);
                var filledSlots = slotPositions.Sum(x => x.FilledSlots);

                var careerInternships = s.Internships
                    .Where(i => i.Status != IntStatus.Cancelled && SameName(i.Career, name)).ToList();

                return new PlacementRow
                {
                    Career = name,
                    EnabledStudents = enabled.Count,
                    PlacedStudents = placed,
                    UnplacedStudents = unplaced,
                    PlacementRate = Pct(placed, placed + unplaced),
                    PublishedPositions = careerPositions.Count(x => x.Status == PosStatus.Published),
                    TotalSlots = totalSlots,
                    FilledSlots = filledSlots,
                    AvailableSlots = totalSlots - filledSlots,
                    Applications = s.Applications.Count(a => SameName(a.Career, name)),
                    AvgDaysToPlacement = AvgDaysToPlacement(careerInternships, appById)
                };
            })
            .ToList();
    }

    private static List<CompanyRow> BuildCompanies(Scope s)
    {
        var companyId = s.Filter.CompanyId?.Trim();

        return s.Data.Companies
            .Where(c => string.IsNullOrWhiteSpace(companyId) || c.Id == companyId)
            .Select(c =>
            {
                var pos = s.Positions.Where(p => p.CompanyId == c.Id).ToList();
                var slotPositions = pos.Where(x => x.Status is PosStatus.Published or PosStatus.Closed or PosStatus.Suspended).ToList();
                var interns = s.Internships.Where(i => i.CompanyId == c.Id && i.Status != IntStatus.Cancelled).ToList();

                return new CompanyRow
                {
                    CompanyId = c.Id,
                    Name = c.Name,
                    ApprovalStatus = c.ApprovalStatus,
                    IsActive = c.IsActive,
                    Positions = pos.Count,
                    PublishedPositions = pos.Count(x => x.Status == PosStatus.Published),
                    TotalSlots = slotPositions.Sum(x => x.TotalSlots),
                    FilledSlots = slotPositions.Sum(x => x.FilledSlots),
                    Applications = s.Applications.Count(a => a.CompanyId == c.Id),
                    InternshipsInProgress = interns.Count(i => i.Status == IntStatus.InProgress),
                    InternshipsFinished = interns.Count(i => i.Status == IntStatus.Finished),
                    ValidatedHours = Math.Round(interns.Sum(i => i.ValidatedHours), 2)
                };
            })
            .OrderBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
    private static List<string> CareerNames(Scope s, bool includeStudents)
    {
        IEnumerable<string> names = s.Data.Careers.Select(c => c.Name)
            .Concat(s.Positions.Select(p => p.Career));

        if (includeStudents)
            names = names.Concat(s.Students.Where(x => !string.IsNullOrWhiteSpace(x.Career)).Select(x => x.Career!));

        var career = s.Filter.Career?.Trim();

        return names
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Where(n => string.IsNullOrWhiteSpace(career) || SameName(n, career))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private static bool SameName(string? a, string? b) =>
        string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);

    private static double Pct(double part, double total) =>
        total <= 0 ? 0 : Math.Round(part / total * 100, 1);

    private static double? Average(IEnumerable<double> values)
    {
        var list = values.ToList();
        return list.Count == 0 ? null : Math.Round(list.Average(), 1);
    }
    private static double? AvgDaysToPlacement(IEnumerable<Internship> list, Dictionary<string, JobApplication> appById) =>
        Average(list
            .Where(i => appById.ContainsKey(i.ApplicationId))
            .Select(i => (i.StartDate - appById[i.ApplicationId].CreatedAt).TotalDays));
    private static DateTime BucketStart(DateTime date, bool month) =>
        month
            ? new DateTime(date.Year, date.Month, 1)
            : date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    private static DateTime Next(DateTime bucket, bool month) =>
        month ? bucket.AddMonths(1) : bucket.AddDays(7);
    }
