namespace DailyReportTool.Models;

public class Worklog
{
    public string IssueKey { get; set; } = string.Empty;
    public string IssueSummary { get; set; } = string.Empty;
    public int TimeSpentSeconds { get; set; }
    public string Description { get; set; } = string.Empty;
}