using DailyReportTool.Models;
using Newtonsoft.Json;

namespace DailyReportTool.Services;

public class BacklogService
{
    private readonly string _dataPath;
    private readonly string _backlogFile;

    public BacklogService()
    {
        _dataPath = Path.Combine(AppContext.BaseDirectory, "data");
        _backlogFile = Path.Combine(_dataPath, "backlog.json");
        EnsureDataDirectory();
    }

    private void EnsureDataDirectory()
    {
        if (!Directory.Exists(_dataPath))
            Directory.CreateDirectory(_dataPath);

        if (!File.Exists(_backlogFile))
        {
            var defaultBacklog = new Backlog();
            Save(defaultBacklog);
        }
    }

    public Backlog Load()
    {
        try
        {
            var json = File.ReadAllText(_backlogFile);
            return JsonConvert.DeserializeObject<Backlog>(json) ?? new Backlog();
        }
        catch
        {
            return new Backlog();
        }
    }

    public void Save(Backlog backlog)
    {
        var json = JsonConvert.SerializeObject(backlog, Formatting.Indented);
        File.WriteAllText(_backlogFile, json);
    }
}