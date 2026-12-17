namespace SIGEPP_G2.DTOs.Reports;

public class ReportFilter
{
    public string? Career { get; set; }

    public string? CompanyId { get; set; }
    
    public DateTime? From { get; set; }
    
    public DateTime? To { get; set; }
    
    public string Granularity { get; set; } = "week";
}

public class PositionsSummary
{
    public int Total { get; set; }
    public int InReview { get; set; }
    public int Published { get; set; }
    public int Suspended { get; set; }
    public int Closed { get; set; }
    public int Rejected { get; set; }
    public int Occupied { get; set; }
    public int Vacant { get; set; }
    public int WithouthApplicants { get; set; }
}
public class SlotsSummary
{
    public int Total { get; set; }
    public int Filled { get; set; }
    public int Available { get; set; }
    public double FillRate { get; set; }
}

public class StudentsSummary
{
    public int Total { get; set; }
    public int Enabled { get; set; }
    public int NotEnabled { get; set; }
    public int Placed { get; set; }
    public int Unplaced { get; set; }
    
    public double PlacementRate { get; set; }
}

public class ApplicationsSummary
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Accepted { get; set; }
    public int Rejected { get; set; }
    public int Cancelled { get; set; }
}

public class InternshipsSummary
{
    public int Total { get; set; }
    public int InProgress { get; set; }
    public int Finished { get; set; }
    public int Cancelled { get; set; }
    public double RequiredHours { get; set; }
    public double ValidatedHours { get; set; }
}

public class AveragesSummary
{
    public double? DaysToPublish { get; set; }
    public double? DaysToPlacement { get; set; }
    public double? InternshipDurationDays { get; set; }
}

public class SummaryReport
{
    public DateTime GeneratedAt { get; set; }
    public ReportFilter Filters { get; set; } = new();
    public PositionsSummary Positions { get; set; } = new();
    public SlotsSummary Slots { get; set; } = new();
    public StudentsSummary Students { get; set; } = new();
    public ApplicationsSummary Applications { get; set; } = new();
    public InternshipsSummary Internships { get; set; } = new();
    public AveragesSummary Averages { get; set; } = new();
}
public class CareerPositionStat
{
    public string Career { get; set; } = string.Empty;
    public int Positions { get; set; }
    public int Published { get; set; }
    public int Occupied { get; set; }
    public int Vacant { get; set; }
    public int TotalSlots { get; set; }
    public int FilledSlots { get; set; }
    public int AvailableSlots { get; set; }
}
public class CategoryCount
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TrendPoint
{
    public DateTime Start { get; set; }
    public string Label { get; set; } = string.Empty;
    public int Positions { get; set; }
    public int Applications { get; set; }
    public int Placements { get; set; }
}

public class TrendReport
{
    public string Granularity { get; set; } = "week";
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<TrendPoint> Points { get; set; } = new();
}

public class PlacementRow
{
    public string Career { get; set; } = string.Empty;
    public int EnabledStudents { get; set; }
    public int PlacedStudents { get; set; }
    public int UnplacedStudents { get; set; }
    public double PlacementRate { get; set; }
    public int PublishedPositions { get; set; }
    public int TotalSlots { get; set; }
    public int FilledSlots { get; set; }
    public int AvailableSlots { get; set; }
    public int Applications { get; set; }
    public double? AvgDaysToPlacement { get; set; }
}

public class CompanyRow
{
    public string CompanyId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int Positions { get; set; }
    public int PublishedPositions { get; set; }
    public int TotalSlots { get; set; }
    public int FilledSlots { get; set; }
    public int Applications { get; set; }
    public int InternshipsInProgress { get; set; }
    public int InternshipsFinished { get; set; }
    public double ValidatedHours { get; set; }
}

public class DashboardReport
{
    public DateTime GeneratedAt { get; set; }
    public SummaryReport Summary { get; set; } = new();
    public List<CareerPositionStat> PositionsByCareer { get; set; } = new();
    public List<CategoryCount> StudentsByStatus { get; set; } = new();
    public List<CategoryCount> ApplicationsByStatus { get; set; } = new();
    public TrendReport Trends { get; set; } = new();
    public List<PlacementRow> PlacementByCareer { get; set; } = new();
    public List<CompanyRow> Companies { get; set; } = new();
}
