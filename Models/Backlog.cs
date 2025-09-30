namespace DailyReportTool.Models;

public class Backlog
{
    public List<string> PrevisionsJournee { get; set; } = new();
    public List<string> DansLesCartons { get; set; } = new();
    public List<string> TMA { get; set; } = new();
}