namespace TATOOLS.Web.Models;

public class ProjectTimelineViewModel
{
    public List<Project> Projects { get; set; } = new();

    public DateOnly TimelineStart { get; set; }

    public DateOnly TimelineEnd { get; set; }

    public List<TimelineMonth> Months { get; set; } = new();

    public int TotalDays =>
        TimelineEnd.DayNumber - TimelineStart.DayNumber;
}

public class TimelineMonth
{
    public string Label { get; set; } = string.Empty;

    public double Left { get; set; }

    public double Width { get; set; }
}