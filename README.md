# 📊 Daily Report Tool

Générateur automatique de rapports Daily quotidiens depuis Tempo et JIRA.

## 🎯 Fonctionnalités

- ✅ Récupération automatique des worklogs Tempo (dernier jour travaillé)
- ✅ Récupération automatique des issues JIRA assignées
- ✅ Génération du rapport formaté
- ✅ Copie automatique dans le presse-papier
- ✅ Menu interactif pour éditer le backlog et les tâches de maintenance
- ✅ Persistance des données dans un fichier JSON
- ✅ Détection intelligente du dernier jour travaillé (gère les week-ends)

## 📋 Prérequis

- .NET 9.0 SDK
- Compte JIRA Cloud
- Tempo Timesheets

## 🔐 Configuration des Tokens API

### 1. Obtenir le Token API JIRA

1. Allez sur : https://id.atlassian.com/manage-profile/security/api-tokens
2. Cliquez sur "Create API token"
3. Nommez-le (ex: "DailyReportTool")
4. Copiez le token (⚠️ affiché une seule fois)

### 2. Obtenir le Token API Tempo

1. Dans JIRA → Apps → Tempo → Settings
2. API Integration → New Token
3. Nommez-le et copiez-le

### 3. Obtenir votre Account ID

1. Allez sur : https://votre-entreprise.atlassian.net/jira/people/
2. Cliquez sur votre profil
3. L'URL contient votre Account ID : `.../people/{ACCOUNT_ID}`
   - Exemple : `https://votre-entreprise.atlassian.net/jira/people/5f8a1234567890abcdef1234`
   - Account ID = `5f8a1234567890abcdef1234`

## ⚙️ Configuration

1. **Copiez** `appsettings.example.json` vers `appsettings.json`
2. **Copiez** `data/backlog.example.json` vers `data/backlog.json`
3. **Éditez** `appsettings.json` avec vos valeurs :

```json
{
  "Jira": {
    "BaseUrl": "https://votre-entreprise.atlassian.net",
    "Email": "votre-email@entreprise.com",
    "ApiToken": "VOTRE_TOKEN_API_JIRA"
  },
  "Tempo": {
    "ApiToken": "VOTRE_TOKEN_API_TEMPO",
    "AccountId": "VOTRE_ACCOUNT_ID_ATLASSIAN"
  }
}
```

## 🚀 Utilisation

### Lancer l'application

```bash
cd DailyReportTool
dotnet run
```

### Workflow

1. **L'outil récupère** :
   - ✅ Vos worklogs Tempo du dernier jour travaillé
   - ✅ Vos issues JIRA assignées

2. **Génère le rapport formaté** :
   ```
   🗓️ Lundi 30 Septembre 2025

   🌟 Résumé de la veille :
   🔹[PROJET-123]
   Travail sur le module d'authentification

   📋 Prévision de la journée :
   1. 🔸[PROJET-456] Implémenter la connexion utilisateur
       • Concevoir le formulaire de connexion
       • Ajouter la génération de token JWT
   ...
   ```

3. **Copie automatiquement** dans le presse-papier

4. **Affiche le menu interactif** :
   - 📦 Éditer "Dans les cartons"
   - 📞 Éditer "TMA"
   - 📝 Éditer "Prévision de la journée"
   - 🔄 Régénérer le rapport
   - ❌ Quitter

### Éditer Dans les cartons / TMA / Prévision de la journée

- **Ajouter** un élément
- **Supprimer** un élément existant
- **Modifier** un élément existant

Les modifications sont **automatiquement sauvegardées** dans `data/backlog.json`.

## 📁 Structure du projet

```
DailyReportTool/
├── Models/              # DTOs (Worklog, JiraIssue, Backlog, etc.)
├── Services/
│   ├── BacklogService.cs      # Gestion du fichier backlog.json
│   ├── JiraService.cs         # API JIRA
│   ├── TempoService.cs        # API Tempo
│   ├── ReportGenerator.cs     # Génération du rapport formaté
│   └── MenuService.cs         # Menu interactif (Spectre.Console)
├── data/
│   ├── backlog.json           # Persistance du backlog + maintenance
│   └── backlog.example.json   # Fichier template
├── appsettings.json           # Configuration (tokens, URLs)
├── appsettings.example.json   # Template de configuration
└── Program.cs                 # Point d'entrée
```

## 🔧 Développement

### Compiler

```bash
dotnet build
```

### Publier (exécutable standalone)

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

L'exécutable sera dans : `bin/Release/net9.0/win-x64/publish/`

## 🐛 Dépannage

### Erreur "Configuration invalide"

➡️ Vérifiez que `appsettings.json` est correctement rempli avec vos tokens.

### Erreur "401 Unauthorized" (JIRA)

➡️ Vérifiez :
- Votre email JIRA
- Votre Token API JIRA
- Votre Account ID

### Erreur "401 Unauthorized" (Tempo)

➡️ Vérifiez votre Token API Tempo.

### Aucun worklog récupéré

➡️ Vérifiez que vous avez enregistré du temps dans Tempo lors du dernier jour travaillé.

## 📦 Packages NuGet utilisés

- `Newtonsoft.Json` (13.0.3) - Sérialisation JSON
- `RestSharp` (112.1.0) - Client HTTP REST
- `TextCopy` (6.2.1) - Opérations presse-papier
- `Spectre.Console` (0.48.0) - Interface CLI interactive
- `Microsoft.Extensions.Configuration.Json` (9.0.0) - Configuration
- `Microsoft.Extensions.Configuration.Binder` (9.0.0) - Binding de configuration

## 📝 Notes

- Les worklogs sont récupérés pour le **dernier jour travaillé** (gère automatiquement les week-ends)
- Les issues JIRA sont filtrées par **assignee = vous** et **resolution = Unresolved**
- Le rapport est **automatiquement copié** dans le presse-papier
- Le backlog et les tâches de maintenance sont **persistés** dans `data/backlog.json`
- La prévision de la journée est éditable et persistée entre les sessions

## 🤝 Contribution

Les contributions sont les bienvenues ! N'hésitez pas à ouvrir une issue ou une pull request.

## 📜 Licence

MIT