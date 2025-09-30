using DailyReportTool.Models;
using Spectre.Console;

namespace DailyReportTool.Services;

public class MenuService
{
    private readonly BacklogService _backlogService;

    public MenuService(BacklogService backlogService)
    {
        _backlogService = backlogService;
    }

    public void ShowMainMenu(string generatedReport)
    {
        while (true)
        {
            AnsiConsole.Clear();

            // Afficher le rapport généré
            var panel = new Panel(Markup.Escape(generatedReport))
            {
                Header = new PanelHeader("📊 [bold yellow]Rapport Daily Généré[/]"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Green)
            };
            AnsiConsole.Write(panel);

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[green]✅ Rapport copié dans le presse-papier ![/]");
            AnsiConsole.WriteLine();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Que voulez-vous faire ?[/]")
                    .AddChoices(new[]
                    {
                        "📋 Éditer 'Prévisions de la journée'",
                        "📦 Éditer 'Dans les cartons'",
                        "📞 Éditer 'TMA'",
                        "🔄 Régénérer le rapport",
                        "❌ Quitter"
                    }));

            switch (choice)
            {
                case "📋 Éditer 'Prévisions de la journée'":
                    EditPrevisionsJournee();
                    break;
                case "📦 Éditer 'Dans les cartons'":
                    EditDansLesCartons();
                    break;
                case "📞 Éditer 'TMA'":
                    EditTMA();
                    break;
                case "🔄 Régénérer le rapport":
                    return; // Retourne pour régénérer
                case "❌ Quitter":
                    Environment.Exit(0);
                    break;
            }
        }
    }

    private void EditPrevisionsJournee()
    {
        var backlog = _backlogService.Load();

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[yellow]📋 Prévisions de la journée[/]"));
            AnsiConsole.WriteLine();

            if (backlog.PrevisionsJournee.Any())
            {
                for (int i = 0; i < backlog.PrevisionsJournee.Count; i++)
                {
                    AnsiConsole.MarkupLine($"[cyan]{i + 1}.[/] {Markup.Escape(backlog.PrevisionsJournee[i])}");
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[dim]Aucun item[/]");
            }

            AnsiConsole.WriteLine();

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Action:")
                    .AddChoices(new[]
                    {
                        "➕ Ajouter un item",
                        "🗑️ Supprimer un item",
                        "✏️ Modifier un item",
                        "⬅️ Retour"
                    }));

            switch (action)
            {
                case "➕ Ajouter un item":
                    var newItem = AnsiConsole.Ask<string>("Entrez le nouveau item:");
                    backlog.PrevisionsJournee.Add(newItem);
                    _backlogService.Save(backlog);
                    AnsiConsole.MarkupLine("[green]✅ Item ajouté ![/]");
                    Thread.Sleep(1000);
                    break;

                case "🗑️ Supprimer un item":
                    if (!backlog.PrevisionsJournee.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à supprimer[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToDelete = AnsiConsole.Ask<int>("Entrez le numéro de l'item à supprimer:") - 1;
                    if (indexToDelete >= 0 && indexToDelete < backlog.PrevisionsJournee.Count)
                    {
                        backlog.PrevisionsJournee.RemoveAt(indexToDelete);
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item supprimé ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "✏️ Modifier un item":
                    if (!backlog.PrevisionsJournee.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à modifier[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToEdit = AnsiConsole.Ask<int>("Entrez le numéro de l'item à modifier:") - 1;
                    if (indexToEdit >= 0 && indexToEdit < backlog.PrevisionsJournee.Count)
                    {
                        var editedItem = AnsiConsole.Ask<string>("Entrez le nouveau texte:");
                        backlog.PrevisionsJournee[indexToEdit] = editedItem;
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item modifié ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "⬅️ Retour":
                    return;
            }
        }
    }

    private void EditDansLesCartons()
    {
        var backlog = _backlogService.Load();

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[yellow]📦 Dans les cartons[/]"));
            AnsiConsole.WriteLine();

            if (backlog.DansLesCartons.Any())
            {
                for (int i = 0; i < backlog.DansLesCartons.Count; i++)
                {
                    AnsiConsole.MarkupLine($"[cyan]{i + 1}.[/] {Markup.Escape(backlog.DansLesCartons[i])}");
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[dim]Aucun item[/]");
            }

            AnsiConsole.WriteLine();

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Action:")
                    .AddChoices(new[]
                    {
                        "➕ Ajouter un item",
                        "🗑️ Supprimer un item",
                        "✏️ Modifier un item",
                        "⬅️ Retour"
                    }));

            switch (action)
            {
                case "➕ Ajouter un item":
                    var newItem = AnsiConsole.Ask<string>("Entrez le nouveau item:");
                    backlog.DansLesCartons.Add(newItem);
                    _backlogService.Save(backlog);
                    AnsiConsole.MarkupLine("[green]✅ Item ajouté ![/]");
                    Thread.Sleep(1000);
                    break;

                case "🗑️ Supprimer un item":
                    if (!backlog.DansLesCartons.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à supprimer[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToDelete = AnsiConsole.Ask<int>("Entrez le numéro de l'item à supprimer:") - 1;
                    if (indexToDelete >= 0 && indexToDelete < backlog.DansLesCartons.Count)
                    {
                        backlog.DansLesCartons.RemoveAt(indexToDelete);
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item supprimé ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "✏️ Modifier un item":
                    if (!backlog.DansLesCartons.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à modifier[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToEdit = AnsiConsole.Ask<int>("Entrez le numéro de l'item à modifier:") - 1;
                    if (indexToEdit >= 0 && indexToEdit < backlog.DansLesCartons.Count)
                    {
                        var editedItem = AnsiConsole.Ask<string>("Entrez le nouveau texte:");
                        backlog.DansLesCartons[indexToEdit] = editedItem;
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item modifié ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "⬅️ Retour":
                    return;
            }
        }
    }

    private void EditTMA()
    {
        var backlog = _backlogService.Load();

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[yellow]📞 TMA[/]"));
            AnsiConsole.WriteLine();

            if (backlog.TMA.Any())
            {
                for (int i = 0; i < backlog.TMA.Count; i++)
                {
                    AnsiConsole.MarkupLine($"[cyan]{i + 1}.[/] {Markup.Escape(backlog.TMA[i])}");
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[dim]Aucun item[/]");
            }

            AnsiConsole.WriteLine();

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Action:")
                    .AddChoices(new[]
                    {
                        "➕ Ajouter un item",
                        "🗑️ Supprimer un item",
                        "✏️ Modifier un item",
                        "⬅️ Retour"
                    }));

            switch (action)
            {
                case "➕ Ajouter un item":
                    var newItem = AnsiConsole.Ask<string>("Entrez le nouveau item:");
                    backlog.TMA.Add(newItem);
                    _backlogService.Save(backlog);
                    AnsiConsole.MarkupLine("[green]✅ Item ajouté ![/]");
                    Thread.Sleep(1000);
                    break;

                case "🗑️ Supprimer un item":
                    if (!backlog.TMA.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à supprimer[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToDelete = AnsiConsole.Ask<int>("Entrez le numéro de l'item à supprimer:") - 1;
                    if (indexToDelete >= 0 && indexToDelete < backlog.TMA.Count)
                    {
                        backlog.TMA.RemoveAt(indexToDelete);
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item supprimé ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "✏️ Modifier un item":
                    if (!backlog.TMA.Any())
                    {
                        AnsiConsole.MarkupLine("[red]Aucun item à modifier[/]");
                        Thread.Sleep(1500);
                        break;
                    }
                    var indexToEdit = AnsiConsole.Ask<int>("Entrez le numéro de l'item à modifier:") - 1;
                    if (indexToEdit >= 0 && indexToEdit < backlog.TMA.Count)
                    {
                        var editedItem = AnsiConsole.Ask<string>("Entrez le nouveau texte:");
                        backlog.TMA[indexToEdit] = editedItem;
                        _backlogService.Save(backlog);
                        AnsiConsole.MarkupLine("[green]✅ Item modifié ![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Index invalide[/]");
                    }
                    Thread.Sleep(1000);
                    break;

                case "⬅️ Retour":
                    return;
            }
        }
    }
}