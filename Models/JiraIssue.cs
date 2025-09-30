namespace DailyReportTool.Models;

public class JiraIssue
{
    public string Key { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}