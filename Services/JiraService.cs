using DailyReportTool.Models;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;

namespace DailyReportTool.Services;

public class JiraService
{
    private readonly RestClient _client;
    private readonly string _accountId;

    public JiraService(string baseUrl, string email, string apiToken, string accountId)
    {
        var options = new RestClientOptions(baseUrl)
        {
            Authenticator = new HttpBasicAuthenticator(email, apiToken)
        };
        _client = new RestClient(options);
        _accountId = accountId;
    }

    public async Task<List<JiraIssue>> GetAssignedIssuesAsync()
    {
        try
        {
            var request = new RestRequest("/rest/api/3/search");
            request.AddQueryParameter("jql", $"assignee = {_accountId} AND resolution = Unresolved ORDER BY updated DESC");
            request.AddQueryParameter("maxResults", "50");
            request.AddQueryParameter("fields", "summary,status,project");

            var response = await _client.ExecuteAsync(request);

            if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                return new List<JiraIssue>();

            var json = JObject.Parse(response.Content);
            var issues = json["issues"]?.ToObject<JArray>();

            if (issues == null)
                return new List<JiraIssue>();

            var result = new List<JiraIssue>();
            foreach (var issue in issues)
            {
                result.Add(new JiraIssue
                {
                    Key = issue["key"]?.ToString() ?? "",
                    Summary = issue["fields"]?["summary"]?.ToString() ?? "",
                    Project = issue["fields"]?["project"]?["name"]?.ToString() ?? "",
                    Status = issue["fields"]?["status"]?["name"]?.ToString() ?? ""
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur JIRA API: {ex.Message}");
            return new List<JiraIssue>();
        }
    }
}