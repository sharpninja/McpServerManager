# QBrain.AI Manager

QBrain.AI Manager provides an Avalonia desktop app, the `mcp-web` management interface, and the Director terminal tool for QBrain.AI. The desktop app lets you inspect coding-assistant sessions, prompts, context, and recorded actions. The Web interface provides workspaces, TODOs, memory, sessions, templates, context search, and a health dashboard.

Repository: [sharpninja/McpServerManager](https://github.com/sharpninja/McpServerManager)

## Key Features

*   **Unified Dashboard**: Aggregates logs from different AI providers (Copilot, Cursor) into a single, searchable interface.
*   **Tree Navigation**: filesystem watcher monitors a target directory for log files, automatically indexing them into a navigation tree.
*   **Detailed Request Analysis**:
    *   **Interpretation & Metadata**: Displays extracted metadata, user intent interpretation, and key decisions.
    *   **Context Inspection**: View the exact context (code snippets, files) sent to the LLM.
    *   **Action Tracking**: visualizes automated actions (file creation, edits, command execution) in a structured grid.
    *   **JSON Inspector**: Built-in JSON viewer to inspect the raw underlying data for deep debugging.
*   **Markdown Rendering**: Integrated `markdig`-based markdown viewer for rendering log content and associated documentation.
*   **Responsive UI**: Modern, light-theme interface with collapsible sections and persistent window state.
*   **Director + Web Memory (Viewer CRUD)**: Shipped in PLAN-MANAGER-MEMORY-UI-001 (PR #7, tip `e1636b34`). Director TUI exposes a Viewer Memory tab immediately after Sessions (list/get/add/update/remove). Mcp-Web exposes `/memory` and `/memory/{Id}` with a NavLink after Todos and before Triage. Version is display-only (D11) on both hosts. Box H-done AGREE (Accuracy 99 / Completeness 99) plus lab receipts live under `docs/receipts/PLAN-MANAGER-MEMORY-UI-001/`. Headless Director lab path: Terminal.Gui `FakeDriver` + `MemoryScreen` Subviews walk; MCP awaits after `Application.Shutdown()`.

## Data Ingestion

The application monitors a specified directory (e.g., `docs/requests`) for JSON and Markdown log files. It supports custom schema formats used to track AI interactions:

*   **Copilot Logs**: JSON-based session logs containing request/response cycles, token usage metrics, and workspace context.
*   **Cursor Logs**: JSON/Markdown hybrid logs capturing "Tab" requests, diffs, and chat history.

## Usage

1.  **Configure Directory**: Point the application to the root folder containing your request logs.
2.  **Browse Sessions**: Use the tree view on the left to navigate through sessions organized by date or folder structure.
3.  **Inspect Requests**: Click on a specific request to view its details in the main panel.
    *   Expand the **Actions** grid to see what file changes were performed.
    *   Check **Interpretation** to understand how the AI understood the task.
    *   Use the **Original JSON** expander to see the raw data fields.

## Configuration

Edit `src/McpServerManager.Desktop/appsettings.config` (copied next to the executable) to set `Mcp.BaseUrl`, `Paths.SessionsRootPath`, `Paths.HtmlCacheDirectory`, and `Paths.CssFallbackPath`. Session logs are loaded from `Mcp.BaseUrl` (`/mcpserver/sessionlog`), while `Paths.*` is still used for documents/source context and markdown CSS fallback. `Paths.HtmlCacheDirectory` supports environment variables such as `%TEMP%`.

## Tech Stack

*   **Framework**: Avalonia UI (Cross-platform .NET XAML framework)
*   **Language**: C# / .NET 10
*   **Parsing**: `System.Text.Json` with custom robust parsing for flexible schemas.
*   **Markdown**: `Markdig.Avalonia` for rendering formatted text.
*   **Director CLI**: global tool `SharpNinja.McpServer.Director`, command line parsed with System.CommandLine 2.0.12 (`SetAction`). See `src/McpServerManager.Director/README.md`.

## Build and run

Install the published Web tool with the .NET 10 SDK:

```powershell
dotnet tool install --global SharpNinja.McpServer.Web
mcp-web
```

Run the Avalonia desktop app from the repository root:

```powershell
dotnet run --project src/McpServerManager.Desktop/McpServerManager.Desktop.csproj
```

## Deployment automation

Use NUKE from the repo root as the build and deployment entry point for local automation and CI. To rebuild and reinstall only the local Web tool, run `./build.ps1 UpdateWebUiTool --configuration Release --skip-version-bump`.

The [migrated v0.8 plan](https://github.com/sharpninja/McpServerManager/blob/20be9bf72ed7011714eee4157cf72ab04e69530d/docs/plans/PLAN-WEBREQS-001.migration-draft.yaml) and [migration ledger](https://github.com/sharpninja/McpServerManager/blob/20be9bf72ed7011714eee4157cf72ab04e69530d/docs/plans/PLAN-WEBREQS-001.migration-ledger.md) track the shared CQRS foundation, Requirements screens, and cross-host UI validation under `PLAN-WEBREQS-001`. See the [mcp-web architecture](https://github.com/sharpninja/McpServerManager/wiki/Mcp-Web-Architecture) and [Web UI requirements](https://github.com/sharpninja/McpServerManager/wiki/Requirements-WebUI).

```powershell
.\build.ps1
.\build.ps1 DeployAll
.\build.ps1 DeployAll --deploy-selection Director,WebUi,DesktopMsix
.\build.ps1 DeployAll --what-if
.\build.ps1 DeployAll --configuration Debug --deploy-selection Director,WebUi
```

```bash
bash ./build.sh VersionInfo --json-output-path artifacts/version.json
bash ./build.sh BuildDesktopDeb --package-version <semver>
```

### Publish the .NET tools

On Windows, with .NET SDK 10.0.300 or newer, `nuget.exe`, and `NUGET_API_KEY` set in the environment:

```powershell
.\build.ps1 PublishTools --what-if --package-version <semver>
.\build.ps1 PublishTools --package-version <semver>
```

`PublishTools` packs `SharpNinja.McpServer.Director` (`director`) and `SharpNinja.McpServer.Web` (`mcp-web`) at the same version, then pushes both packages to NuGet.org. Each tool contains a portable launcher plus Windows x64 and Linux x64 executable payloads and selects the matching executable at runtime. The web package uses its Blazor Hybrid payload on Windows and ASP.NET Core payload on Linux. Use `--nuget-source <feed>` to publish to another feed, such as a local validation folder. The API key is read from `NUGET_API_KEY`; it is not passed on the command line.

Current target names:
- `Director`
- `WebUi`
- `AndroidPhone`
- `AndroidEmulator`
- `DesktopMsix`
- `DesktopDeb`

Behavior notes:
- `build.ps1` and `build.sh` are the primary entry points; they invoke `build\Build.csproj` with the repo root wired up for NUKE.
- When invoked with no arguments, the root wrappers forward `--help` so you see NUKE help instead of accidentally running a default target.
- For convenience, the wrappers treat the first bare argument as `--target`, so commands like `.\build.ps1 DeployAll --what-if` work without spelling out `--target`.
- `.github\workflows\build-android.yml` is intentionally thin: the workflow restores tools and runner prerequisites, then delegates versioning, packaging, release, F-Droid, and Pages assembly to NUKE targets.
- The build is best-effort for deploy-all: unavailable targets are skipped and reported in the final summary.
- `--what-if` is the standard dry-run mechanism for NUKE-backed targets.
- `DesktopMsix` deployment auto-elevates only the certificate trust step through `gsudo`, then installs the package back in the invoking user context to ensure the app registers for the actual desktop user.
- `DesktopDeb` installation on Windows launches an interactive WSL `sudo` prompt so the user can enter their password when package installation is requested.
- Legacy files under `scripts\` now act as compatibility wrappers so existing commands continue to work while NUKE owns the orchestration logic.
- For independent target execution, import `scripts\DeployAllTargets.psm1` and call the exported compatibility functions directly, for example `Invoke-DeployDirectorTool -Configuration Debug -WhatIf`.

Validation commands:
- `dotnet build build\Build.csproj -nologo`
- `dotnet build src\McpServerManager.Desktop\McpServerManager.Desktop.csproj -nologo`
- `Invoke-Pester -Path scripts\DeployAllTargets.Tests.ps1 -Output Detailed -CI`

### WSL with WSLg

On WSL with WSLg enabled (Windows 11), the app window should appear on the Windows desktop. If it doesn’t:

1. **Check WSLg**: Ensure you’re on Windows 11 with WSLg (no separate X server needed).
2. **Run from project**: `cd src/McpServerManager && dotnet run -c Debug`
3. **Or use the script**: From repo root, `chmod +x run-wslg.sh && ./run-wslg.sh`
4. **Taskbar**: The window may show in the Windows taskbar; click it to bring it to front.
