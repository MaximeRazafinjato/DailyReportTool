namespace DailyReportTool.Models;

public class AppSettings
{
    public JiraSettings Jira { get; set; } = new();
    public TempoSettings Tempo { get; set; } = new();
    public UserSettings User { get; set; } = new();
}

public class JiraSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ApiToken { get; set; } = string.Empty;
}

public class TempoSettings
{
    public string ApiToken { get; set; } = string.Empty;
}

public class UserSettings
{
    public string AccountId { get; set; } = string.Empty;
}