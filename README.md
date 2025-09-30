# 📊 Daily Report Tool

Automated daily report generator from Tempo worklogs and JIRA issues.

## 🎯 Features

- ✅ Automatic Tempo worklogs retrieval (previous working day)
- ✅ Automatic JIRA assigned issues retrieval
- ✅ Formatted daily report generation
- ✅ Automatic clipboard copy
- ✅ Interactive menu to edit backlog and maintenance tasks
- ✅ Data persistence in JSON file
- ✅ Smart last working day detection (handles weekends)

## 📋 Prerequisites

- .NET 9.0 SDK
- JIRA Cloud account
- Tempo Timesheets

## 🔐 API Tokens Configuration

### 1. Get JIRA API Token

1. Go to: https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Name it (e.g., "DailyReportTool")
4. Copy the token (⚠️ shown only once)

### 2. Get Tempo API Token

1. In JIRA → Apps → Tempo → Settings
2. API Integration → New Token
3. Name it and copy it

### 3. Get your Account ID

1. Go to: https://your-company.atlassian.net/jira/people/
2. Click on your profile
3. The URL contains your Account ID: `.../people/{ACCOUNT_ID}`
   - Example: `https://your-company.atlassian.net/jira/people/5f8a1234567890abcdef1234`
   - Account ID = `5f8a1234567890abcdef1234`

## ⚙️ Configuration

1. **Copy** `appsettings.example.json` to `appsettings.json`
2. **Copy** `data/backlog.example.json` to `data/backlog.json`
3. **Edit** `appsettings.json` with your values:

```json
{
  "Jira": {
    "BaseUrl": "https://your-company.atlassian.net",
    "Email": "your-email@company.com",
    "ApiToken": "YOUR_JIRA_API_TOKEN"
  },
  "Tempo": {
    "ApiToken": "YOUR_TEMPO_API_TOKEN",
    "AccountId": "YOUR_ATLASSIAN_ACCOUNT_ID"
  }
}
```

## 🚀 Usage

### Run the application

```bash
cd DailyReportTool
dotnet run
```

### Workflow

1. **The tool retrieves**:
   - ✅ Your Tempo worklogs from last working day
   - ✅ Your assigned JIRA issues

2. **Generates formatted report**:
   ```
   🗓️ Monday 30 September 2025

   🌟 Summary of yesterday:
   🔹[PROJECT-123]
   Worked on authentication module

   📋 Today's plan:
   1. 🔸[PROJECT-456] Implement user login
       • Design login form
       • Add JWT token generation
   ...
   ```

3. **Automatically copies** to clipboard

4. **Shows interactive menu**:
   - 📦 Edit "Backlog"
   - 📞 Edit "Maintenance Tasks"
   - 📝 Edit "Today's Plan"
   - 🔄 Regenerate report
   - ❌ Exit

### Edit Backlog / Maintenance Tasks / Today's Plan

- **Add** an item
- **Delete** an existing item
- **Edit** an existing item

Changes are **automatically saved** to `data/backlog.json`.

## 📁 Project Structure

```
DailyReportTool/
├── Models/              # DTOs (Worklog, JiraIssue, Backlog, etc.)
├── Services/
│   ├── BacklogService.cs      # Manage backlog.json file
│   ├── JiraService.cs         # JIRA API
│   ├── TempoService.cs        # Tempo API
│   ├── ReportGenerator.cs     # Formatted report generation
│   └── MenuService.cs         # Interactive menu (Spectre.Console)
├── data/
│   ├── backlog.json           # Persistence for backlog + maintenance
│   └── backlog.example.json   # Template file
├── appsettings.json           # Configuration (tokens, URLs)
├── appsettings.example.json   # Configuration template
└── Program.cs                 # Entry point
```

## 🔧 Development

### Build

```bash
dotnet build
```

### Publish (standalone executable)

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

The executable will be in: `bin/Release/net9.0/win-x64/publish/`

## 🐛 Troubleshooting

### Error "Invalid configuration"

➡️ Check that `appsettings.json` is properly filled with your tokens.

### Error "401 Unauthorized" (JIRA)

➡️ Verify:
- Your JIRA email
- Your JIRA API Token
- Your Account ID

### Error "401 Unauthorized" (Tempo)

➡️ Check your Tempo API Token.

### No worklogs retrieved

➡️ Verify that you logged time in Tempo on the last working day.

## 📦 NuGet Packages Used

- `Newtonsoft.Json` (13.0.3) - JSON serialization
- `RestSharp` (112.1.0) - HTTP REST client
- `TextCopy` (6.2.1) - Clipboard operations
- `Spectre.Console` (0.48.0) - Interactive CLI interface
- `Microsoft.Extensions.Configuration.Json` (9.0.0) - Configuration
- `Microsoft.Extensions.Configuration.Binder` (9.0.0) - Configuration binding

## 📝 Notes

- Worklogs are retrieved for **last working day** (automatically handles weekends)
- JIRA issues are filtered by **assignee = you** and **resolution = Unresolved**
- Report is **automatically copied** to clipboard
- Backlog and maintenance tasks are **persisted** in `data/backlog.json`
- Daily plan is editable and persisted between sessions

## 🤝 Contribution

Contributions are welcome! Feel free to open an issue or pull request.

## 📜 License

MIT