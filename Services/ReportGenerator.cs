using DailyReportTool.Models;
using System.Globalization;
using System.Text;

namespace DailyReportTool.Services;

public class ReportGenerator
{
    private static readonly Dictionary<int, string> DayEmojis = new()
    {
        { 1, "Lundi" },
        { 2, "Mardi" },
        { 3, "Mercredi" },
        { 4, "Jeudi" },
        { 5, "Vendredi" },
        { 6, "Samedi" },
        { 0, "Dimanche" }
    };

    public string GenerateReport(List<Worklog> yesterdayWorklogs, Backlog backlog)
    {
        var sb = new StringBuilder();
        var today = DateTime.Now;
        var culture = new CultureInfo("fr-FR");

        // En-tête
        var dayName = DayEmojis[(int)today.DayOfWeek];
        var monthName = culture.DateTimeFormat.GetMonthName(today.Month);
        var monthNameCapitalized = char.ToUpper(monthName[0]) + monthName.Substring(1);
        sb.AppendLine($"🗓️ {dayName} {today.Day} {monthNameCapitalized} {today.Year} 🗓️");
        sb.AppendLine();

        // Résumé de la veille
        sb.AppendLine("🌟 Résumé de la veille 🌟 :");
        sb.AppendLine();

        if (yesterdayWorklogs.Any())
        {
            var groupedByProject = yesterdayWorklogs
                .GroupBy(w => ExtractProject(w.IssueKey, w.IssueSummary))
                .OrderBy(g => g.Key);

            foreach (var group in groupedByProject)
            {
                sb.AppendLine($"🔹[{group.Key}]");
                foreach (var worklog in group)
                {
                    var description = !string.IsNullOrEmpty(worklog.Description)
                        ? worklog.Description
                        : worklog.IssueSummary;
                    sb.AppendLine($"    {description}");
                }
                sb.AppendLine();
            }
        }
        else
        {
            sb.AppendLine("Aucune activité enregistrée");
            sb.AppendLine();
        }

        // Prévision de la journée
        sb.AppendLine("📋 Prévision de la journée📋 :");

        if (backlog.PrevisionsJournee.Any())
        {
            int groupNumber = 0;
            bool isInGroup = false;

            foreach (var prevision in backlog.PrevisionsJournee)
            {
                // Détecter si c'est un header de projet (🔸[XXX] :)
                if (prevision.StartsWith("🔸["))
                {
                    groupNumber++;
                    sb.AppendLine($"{groupNumber}. {prevision}");
                    isInGroup = true;
                }
                else if (isInGroup)
                {
                    // C'est un item sous le header
                    sb.AppendLine($"    • {prevision}");
                }
                else
                {
                    // Item sans header
                    sb.AppendLine($"    {prevision}");
                }
            }
        }
        else
        {
            sb.AppendLine("🔸À définir");
        }
        sb.AppendLine();

        // Dans les cartons
        sb.AppendLine("📦 Dans les cartons 📦 :");
        sb.AppendLine();

        if (backlog.DansLesCartons.Any())
        {
            foreach (var item in backlog.DansLesCartons)
            {
                sb.AppendLine($"        ▪️{item}");
            }
        }
        else
        {
            sb.AppendLine("        ▪️Rien pour le moment");
        }
        sb.AppendLine();

        // TMA
        sb.AppendLine("📞 Tierce Maintenance Applicative 📞 :");

        if (backlog.TMA.Any())
        {
            foreach (var item in backlog.TMA)
            {
                sb.AppendLine($"        ▪️{item}");
            }
        }

        return sb.ToString();
    }

    private string ExtractProject(string issueKey, string summary = "")
    {
        // Essayer d'extraire depuis l'IssueKey
        if (!string.IsNullOrEmpty(issueKey))
        {
            var parts = issueKey.Split('-');
            if (parts.Length > 0 && !string.IsNullOrEmpty(parts[0]))
                return parts[0];
        }

        // Fallback : chercher un pattern PROJECT-XXX dans le summary
        if (!string.IsNullOrEmpty(summary))
        {
            var match = System.Text.RegularExpressions.Regex.Match(summary, @"\b([A-Z]+)-\d+\b");
            if (match.Success)
                return match.Groups[1].Value;
        }

        return "GENERAL";
    }
}