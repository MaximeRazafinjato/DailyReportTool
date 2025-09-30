using DailyReportTool.Models;
using DailyReportTool.Services;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using TextCopy;

namespace DailyReportTool;

public class Program
{
    private static AppSettings _settings = null!;
    private static BacklogService _backlogService = null!;
    private static JiraService _jiraService = null!;
    private static TempoService _tempoService = null!;
    private static ReportGenerator _reportGenerator = null!;
    private static MenuService _menuService = null!;

    static async Task Main(string[] args)
    {
        try
        {
            // Configuration
            LoadConfiguration();

            // Validation
            if (!ValidateConfiguration())
            {
                AnsiConsole.MarkupLine("[red]❌ Configuration invalide. Veuillez remplir appsettings.json[/]");
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[yellow]Fichier attendu:[/] appsettings.json dans le dossier de l'application");
                AnsiConsole.MarkupLine("[yellow]Voir:[/] https://ftel-app.atlassian.net/");
                return;
            }

            // Initialisation des services
            InitializeServices();

            // Boucle principale
            while (true)
            {
                await GenerateAndDisplayReport();
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex);
            AnsiConsole.MarkupLine($"[red]Erreur fatale: {ex.Message}[/]");
        }
    }

    private static void LoadConfiguration()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(configPath))
        {
            AnsiConsole.MarkupLine($"[red]❌ Fichier appsettings.json introuvable: {configPath}[/]");
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[yellow]Création d'un fichier template...[/]");
            CreateDefaultAppSettings(configPath);
            AnsiConsole.MarkupLine($"[green]✅ Fichier créé: {configPath}[/]");
            AnsiConsole.MarkupLine("[yellow]Veuillez remplir les valeurs et relancer l'application[/]");
            Environment.Exit(0);
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        _settings = configuration.Get<AppSettings>() ?? new AppSettings();
    }

    private static bool ValidateConfiguration()
    {
        return !string.IsNullOrWhiteSpace(_settings.Jira.BaseUrl) &&
               !string.IsNullOrWhiteSpace(_settings.Jira.Email) &&
               !string.IsNullOrWhiteSpace(_settings.Jira.ApiToken) &&
               !string.IsNullOrWhiteSpace(_settings.Tempo.ApiToken) &&
               !string.IsNullOrWhiteSpace(_settings.User.AccountId);
    }

    private static void InitializeServices()
    {
        _backlogService = new BacklogService();
        _jiraService = new JiraService(
            _settings.Jira.BaseUrl,
            _settings.Jira.Email,
            _settings.Jira.ApiToken,
            _settings.User.AccountId
        );
        _tempoService = new TempoService(
            _settings.Tempo.ApiToken,
            _settings.User.AccountId
        );
        _reportGenerator = new ReportGenerator();
        _menuService = new MenuService(_backlogService);
    }

    private static async Task GenerateAndDisplayReport()
    {
        AnsiConsole.Clear();
        AnsiConsole.Status()
            .Start("🔍 Récupération des données...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Dots);
                ctx.SpinnerStyle(Style.Parse("green"));
            });

        // Récupération des données
        var yesterdayWorklogs = await AnsiConsole.Status()
            .StartAsync("📊 Récupération des worklogs Tempo (dernier jour travaillé)...", async ctx =>
            {
                ctx.Spinner(Spinner.Known.Dots);
                return await _tempoService.GetLastWorkingDayWorklogsAsync();
            });

        var backlog = _backlogService.Load();

        // Génération du rapport
        var report = _reportGenerator.GenerateReport(yesterdayWorklogs, backlog);

        // Copie dans le presse-papier
        await ClipboardService.SetTextAsync(report);

        // Afficher le menu
        _menuService.ShowMainMenu(report);
    }

    private static void CreateDefaultAppSettings(string path)
    {
        var defaultSettings = new AppSettings
        {
            Jira = new JiraSettings
            {
                BaseUrl = "https://ftel-app.atlassian.net",
                Email = "votre.email@example.com",
                ApiToken = "VOTRE_JIRA_API_TOKEN"
            },
            Tempo = new TempoSettings
            {
                ApiToken = "VOTRE_TEMPO_API_TOKEN"
            },
            User = new UserSettings
            {
                AccountId = "VOTRE_ACCOUNT_ID"
            }
        };

        var json = System.Text.Json.JsonSerializer.Serialize(defaultSettings, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(path, json);
    }
}