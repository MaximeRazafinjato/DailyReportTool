using DailyReportTool.Models;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;

namespace DailyReportTool.Services;

public class TempoService
{
    private readonly RestClient _client;
    private readonly string _accountId;

    public TempoService(string apiToken, string accountId)
    {
        var options = new RestClientOptions("https://api.tempo.io/4")
        {
            Authenticator = new JwtAuthenticator(apiToken)
        };
        _client = new RestClient(options);
        _accountId = accountId;
    }

    public async Task<List<Worklog>> GetWorklogsForDateAsync(DateTime date)
    {
        try
        {
            var dateStr = date.ToString("yyyy-MM-dd");
            var request = new RestRequest($"/worklogs/user/{_accountId}");
            request.AddQueryParameter("from", dateStr);
            request.AddQueryParameter("to", dateStr);

            var response = await _client.ExecuteAsync(request);

            if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                return new List<Worklog>();

            var json = JObject.Parse(response.Content);
            var results = json["results"]?.ToObject<JArray>();

            if (results == null)
                return new List<Worklog>();

            var worklogs = new List<Worklog>();
            foreach (var item in results)
            {
                worklogs.Add(new Worklog
                {
                    IssueKey = item["issue"]?["key"]?.ToString() ?? "",
                    IssueSummary = item["issue"]?["summary"]?.ToString() ?? "",
                    TimeSpentSeconds = item["timeSpentSeconds"]?.ToObject<int>() ?? 0,
                    Description = item["description"]?.ToString() ?? ""
                });
            }

            return worklogs;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur Tempo API: {ex.Message}");
            return new List<Worklog>();
        }
    }

    public async Task<List<Worklog>> GetLastWorkingDayWorklogsAsync()
    {
        // Chercher le dernier jour avec des worklogs (jusqu'à 7 jours en arrière)
        for (int daysBack = 1; daysBack <= 7; daysBack++)
        {
            var date = DateTime.Now.AddDays(-daysBack);
            var worklogs = await GetWorklogsForDateAsync(date);

            if (worklogs.Any())
            {
                return worklogs;
            }
        }

        return new List<Worklog>();
    }
}