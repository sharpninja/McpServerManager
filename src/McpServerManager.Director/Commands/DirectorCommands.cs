using System.CommandLine;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using McpServer.Cqrs;
using McpServerManager.UI.Core.Messages;
using Spectre.Console;
using static McpServerManager.Director.Commands.CommandHelpers;

namespace McpServerManager.Director.Commands;

/// <summary>
/// FR-MCP-030: Director CLI commands for health, workspace/agent operations, TODO, and session logs.
/// All server interactions dispatch through UI.Core CQRS handlers.
/// </summary>
internal static class DirectorCommands
{
    private static readonly Option<string?> s_workspaceOption = new("--workspace")
    {
        Description = "Workspace path (defaults to current directory)",
    };

    /// <summary>Registers all Director commands on the root command.</summary>
    public static void Register(RootCommand root)
    {
        s_workspaceOption.Aliases.Add("-w");

        root.Add(BuildHealthCommand());
        root.Add(BuildListCommand());
        root.Add(BuildAgentsCommand());
        root.Add(BuildAddCommand());
        root.Add(BuildBanCommand());
        root.Add(BuildUnbanCommand());
        root.Add(BuildDeleteCommand());
        root.Add(BuildValidateCommand());
        root.Add(BuildInitCommand());
        root.Add(BuildAddWorkspaceCommand());
        root.Add(BuildTodoCommand());
        root.Add(BuildSessionLogCommand());
    }

    private static Command BuildHealthCommand()
    {
        var cmd = new Command("health", "Check MCP server health") { s_workspaceOption };
        cmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                try
                {
                    var result = await dispatcher.QueryAsync(new CheckHealthQuery()).ConfigureAwait(true);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        Error(result.Error ?? "Health check failed.");
                        return;
                    }

                    var snapshot = result.Value;
                    var server = snapshot.ServerBaseUrl
                        ?? context.ControlClient?.BaseUrl
                        ?? context.ActiveWorkspaceClient?.BaseUrl
                        ?? "(unknown)";
                    Success($"Server healthy at {server}");
                    AnsiConsole.MarkupLine($"[dim]{Markup.Escape(snapshot.RawPayload)}[/]");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    Error($"Server unreachable: {ex.Message}");
                }
            }).ConfigureAwait(true);
            return 0;
        });
        return cmd;
    }

    private static Command BuildListCommand()
    {
        var cmd = new Command("list", "List all registered workspaces") { s_workspaceOption };
        cmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, _) =>
            {
                try
                {
                    var result = await dispatcher.QueryAsync(new ListWorkspacesQuery()).ConfigureAwait(true);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        Error(result.Error ?? "Workspace list failed.");
                        return;
                    }

                    var table = new Table();
                    table.AddColumn("Name");
                    table.AddColumn("Path");
                    table.AddColumn("Enabled");

                    foreach (var item in result.Value.Items)
                    {
                        table.AddRow(
                            Markup.Escape(item.Name),
                            Markup.Escape(item.WorkspacePath),
                            item.IsEnabled ? "[green]Yes[/]" : "[red]No[/]");
                    }

                    AnsiConsole.Write(table);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    Error(ex.Message);
                }
            }).ConfigureAwait(true);
            return 0;
        });
        return cmd;
    }

    private static Command BuildAgentsCommand()
    {
        var defCmd = new Command("definitions", "List all agent type definitions");
        defCmd.Aliases.Add("defs");
        defCmd.Add(s_workspaceOption);
        defCmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, _) =>
            {
                var result = await dispatcher.QueryAsync(new ListAgentDefinitionsQuery()).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Failed to load agent definitions.");
                    return;
                }

                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Display Name");
                table.AddColumn("Built-In");

                foreach (var item in result.Value.Items)
                {
                    table.AddRow(
                        Markup.Escape(item.Id),
                        Markup.Escape(item.DisplayName),
                        item.IsBuiltIn ? "[green]Yes[/]" : "No");
                }

                AnsiConsole.Write(table);
            }).ConfigureAwait(true);
            return 0;
        });

        var wsCmd = new Command("workspace", "List agents configured for this workspace");
        wsCmd.Aliases.Add("ws");
        wsCmd.Add(s_workspaceOption);
        wsCmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.QueryAsync(new ListWorkspaceAgentsQuery(workspacePath)).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Failed to load workspace agents.");
                    return;
                }

                var table = new Table();
                table.AddColumn("Agent ID");
                table.AddColumn("Enabled");
                table.AddColumn("Banned");
                table.AddColumn("Isolation");
                table.AddColumn("Last Launched");

                foreach (var item in result.Value.Items)
                {
                    table.AddRow(
                        Markup.Escape(item.AgentId),
                        item.Enabled ? "[green]Yes[/]" : "[red]No[/]",
                        item.Banned ? $"[red]Yes[/] ({Markup.Escape(item.BannedReason ?? "")})" : "[green]No[/]",
                        Markup.Escape(item.AgentIsolation),
                        item.LastLaunchedAt?.ToString("O") ?? "-");
                }

                AnsiConsole.Write(table);
            }).ConfigureAwait(true);
            return 0;
        });

        var eventsCmd = new Command("events", "Show agent lifecycle events");
        var agentIdArg = new Argument<string>("agent-id")
        {
            Description = "Agent type ID",
        };
        var limitOpt = new Option<int>("--limit")
        {
            Description = "Max events to show",
            DefaultValueFactory = _ => 20,
        };
        eventsCmd.Add(agentIdArg);
        eventsCmd.Add(s_workspaceOption);
        eventsCmd.Add(limitOpt);
        eventsCmd.SetAction(async parseResult =>
        {
            var agentId = parseResult.GetValue(agentIdArg);
            var workspace = parseResult.GetValue(s_workspaceOption);
            var limit = parseResult.GetValue(limitOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.QueryAsync(new GetAgentEventsQuery(agentId ?? string.Empty, workspacePath, limit)).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Failed to load events.");
                    return;
                }

                var table = new Table();
                table.AddColumn("Timestamp");
                table.AddColumn("Event");
                table.AddColumn("User");
                table.AddColumn("Details");

                foreach (var item in result.Value.Items)
                {
                    table.AddRow(
                        item.Timestamp.ToString("O"),
                        Markup.Escape(item.EventType.ToString()),
                        Markup.Escape(item.UserId ?? "-"),
                        Markup.Escape(item.Details ?? ""));
                }

                AnsiConsole.Write(table);
            }).ConfigureAwait(true);
            return 0;
        });

        var agentsCmd = new Command("agents", "Manage agents (definitions, workspace configs, events)")
        {
            defCmd,
            wsCmd,
            eventsCmd,
        };
        return agentsCmd;
    }

    private static Command BuildAddCommand()
    {
        var agentIdArg = new Argument<string>("agent-id")
        {
            Description = "Agent type ID to add",
        };
        var isolationOpt = new Option<string>("--isolation")
        {
            Description = "Isolation strategy: worktree or clone",
            DefaultValueFactory = _ => "worktree",
        };
        var enabledOpt = new Option<bool>("--enabled")
        {
            Description = "Whether the agent is enabled",
            DefaultValueFactory = _ => true,
        };

        var cmd = new Command("add", "Add an agent to the current workspace")
        {
            agentIdArg,
            s_workspaceOption,
            isolationOpt,
            enabledOpt,
        };

        cmd.SetAction(async parseResult =>
        {
            var agentId = parseResult.GetValue(agentIdArg);
            var workspace = parseResult.GetValue(s_workspaceOption);
            var isolation = parseResult.GetValue(isolationOpt);
            var enabled = parseResult.GetValue(enabledOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.SendAsync(new AssignWorkspaceAgentCommand
                {
                    AgentId = agentId ?? string.Empty,
                    WorkspacePath = workspacePath,
                    Enabled = enabled,
                    AgentIsolation = isolation ?? "worktree",
                }).ConfigureAwait(true);

                PrintAgentMutationOutcome(result, $"Agent '{agentId}' added to workspace.");
            }).ConfigureAwait(true);
            return 0;
        });

        return cmd;
    }

    private static Command BuildBanCommand()
    {
        var agentIdArg = new Argument<string>("agent-id")
        {
            Description = "Agent type ID to ban",
        };
        var reasonOpt = new Option<string?>("--reason")
        {
            Description = "Reason for banning",
        };
        var globalOpt = new Option<bool>("--global")
        {
            Description = "Ban globally across all workspaces",
            DefaultValueFactory = _ => false,
        };
        var prOpt = new Option<int?>("--until-pr")
        {
            Description = "PR number that must close before unbanning",
        };

        var cmd = new Command("ban", "Ban an agent from a workspace (or globally)")
        {
            agentIdArg,
            s_workspaceOption,
            reasonOpt,
            globalOpt,
            prOpt,
        };

        cmd.SetAction(async parseResult =>
        {
            var agentId = parseResult.GetValue(agentIdArg);
            var workspace = parseResult.GetValue(s_workspaceOption);
            var reason = parseResult.GetValue(reasonOpt);
            var global = parseResult.GetValue(globalOpt);
            var untilPr = parseResult.GetValue(prOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = global ? null : ResolveWorkspacePathOrError(context);
                if (!global && workspacePath is null)
                    return;

                var result = await dispatcher.SendAsync(new BanAgentCommand
                {
                    AgentId = agentId ?? string.Empty,
                    Reason = reason,
                    Global = global,
                    BannedUntilPr = untilPr,
                    WorkspacePath = workspacePath,
                }).ConfigureAwait(true);

                PrintAgentMutationOutcome(result, $"Agent '{agentId}' banned{(global ? " globally" : "")}.");
            }).ConfigureAwait(true);
            return 0;
        });

        return cmd;
    }

    private static Command BuildUnbanCommand()
    {
        var agentIdArg = new Argument<string>("agent-id")
        {
            Description = "Agent type ID to unban",
        };
        var globalOpt = new Option<bool>("--global")
        {
            Description = "Unban globally across all workspaces",
            DefaultValueFactory = _ => false,
        };

        var cmd = new Command("unban", "Unban an agent")
        {
            agentIdArg,
            s_workspaceOption,
            globalOpt,
        };

        cmd.SetAction(async parseResult =>
        {
            var agentId = parseResult.GetValue(agentIdArg);
            var workspace = parseResult.GetValue(s_workspaceOption);
            var global = parseResult.GetValue(globalOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = global ? null : ResolveWorkspacePathOrError(context);
                if (!global && workspacePath is null)
                    return;

                var result = await dispatcher.SendAsync(new UnbanAgentCommand(agentId ?? string.Empty, workspacePath, global)).ConfigureAwait(true);
                PrintAgentMutationOutcome(result, $"Agent '{agentId}' unbanned{(global ? " globally" : "")}.");
            }).ConfigureAwait(true);
            return 0;
        });

        return cmd;
    }

    private static Command BuildDeleteCommand()
    {
        var agentIdArg = new Argument<string>("agent-id")
        {
            Description = "Agent type ID to remove",
        };

        var cmd = new Command("delete", "Remove an agent from the current workspace")
        {
            agentIdArg,
            s_workspaceOption,
        };

        cmd.SetAction(async parseResult =>
        {
            var agentId = parseResult.GetValue(agentIdArg);
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.SendAsync(new DeleteWorkspaceAgentCommand(agentId ?? string.Empty, workspacePath)).ConfigureAwait(true);
                PrintAgentMutationOutcome(result, $"Agent '{agentId}' removed from workspace.");
            }).ConfigureAwait(true);
            return 0;
        });

        return cmd;
    }

    private static Command BuildValidateCommand()
    {
        var cmd = new Command("validate", "Validate the agents.yaml file for a workspace") { s_workspaceOption };
        cmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.QueryAsync(new ValidateAgentQuery(workspacePath)).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Validation failed.");
                    return;
                }

                if (result.Value.Valid)
                    Success("agents.yaml is valid.");
                else
                {
                    Error("agents.yaml validation failed.");
                    if (!string.IsNullOrWhiteSpace(result.Value.Error))
                        AnsiConsole.MarkupLine($"  [dim]{Markup.Escape(result.Value.Error)}[/]");
                }
            }).ConfigureAwait(true);
            return 0;
        });
        return cmd;
    }

    private static Command BuildInitCommand()
    {
        var cmd = new Command("init", "Initialize the current workspace for agent management") { s_workspaceOption };
        cmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, context) =>
            {
                var workspacePath = ResolveWorkspacePathOrError(context);
                if (workspacePath is null)
                    return;

                var result = await dispatcher.SendAsync(new InitWorkspaceCommand(workspacePath)).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Workspace init failed.");
                    return;
                }

                var seededText = result.Value.SeededDefinitions is int seeded ? $" (seeded {seeded})" : "";
                Success($"Workspace initialized for agent management{seededText}.");
            }).ConfigureAwait(true);
            return 0;
        });
        return cmd;
    }

    /// <summary>
    /// FR-MCP-030: Adds CWD (or the specified path) as a new workspace on the QBrain.AI,
    /// waits for the server to write the AGENTS-README-FIRST.yaml marker file, then
    /// verifies trust via HMAC signature check and health nonce echo.
    /// </summary>
    /// <summary>Registers a workspace and verifies the marker issued by the selected server.</summary>
    /// <remarks>
    /// 2026-11-26, FR-DIRECTOR-002, TR-DIRECTOR-AUTH-001.
    /// AC-DIRECTOR-REGISTRATION-REQUEST, AC-DIRECTOR-REGISTRATION-COMPATIBILITY,
    /// AC-DIRECTOR-REGISTRATION-FAILURES.
    /// </remarks>
    private static Command BuildAddWorkspaceCommand()
    {
        var nameOption = new Option<string?>("--name")
        {
            Description = "Display name for the workspace (defaults to directory name)",
        };
        nameOption.Aliases.Add("-n");
        var serverOption = new Option<string>("--server")
        {
            Description = "QBrain.AI base URL",
            DefaultValueFactory = _ => QBrainDefaultKey.DefaultServerUrl,
        };
        serverOption.Aliases.Add("-s");

        var cmd = new Command("add-workspace", "Register CWD as a new QBrain.AI workspace and verify trust")
        {
            s_workspaceOption,
            nameOption,
            serverOption,
        };

        cmd.SetAction(async (parseResult, ct) =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            var name = parseResult.GetValue(nameOption);
            var server = parseResult.GetValue(serverOption) ?? QBrainDefaultKey.DefaultServerUrl;
            var workspacePath = Path.GetFullPath(
                string.IsNullOrWhiteSpace(workspace) ? Environment.CurrentDirectory : workspace.Trim());
            var markerPath = Path.Combine(workspacePath, "AGENTS-README-FIRST.yaml");

            if (File.Exists(markerPath))
            {
                Info($"Workspace already registered: validating trust for {markerPath}...");
                return await ValidateMarkerTrustAsync(workspacePath, markerPath).ConfigureAwait(true) ? 0 : 1;
            }

            name ??= new DirectoryInfo(workspacePath).Name;
            Info($"Registering workspace '{name}' at {workspacePath}...");

            if (!await RegisterWorkspaceAsync(server, workspacePath, name, ct).ConfigureAwait(true))
                return 1;

            Info("Waiting for AGENTS-README-FIRST.yaml...");
            var appeared = await WaitForFileAsync(markerPath, TimeSpan.FromSeconds(30)).ConfigureAwait(true);
            if (!appeared)
            {
                Warn("Marker file was not created within 30 seconds. Check the QBrain.AI logs.");
                return 1;
            }

            return await ValidateMarkerTrustAsync(workspacePath, markerPath).ConfigureAwait(true) ? 0 : 1;
        });

        return cmd;
    }

    /// <summary>Submits the registration to the same QBrain origin that supplied its credential.</summary>
    private static async Task<bool> RegisterWorkspaceAsync(string server, string workspacePath, string name, CancellationToken ct)
    {
        HttpClient client;
        try
        {
            client = QBrainDefaultKey.CreateClient(server);
        }
        catch (ArgumentException)
        {
            Error("Supply a valid QBrain HTTP or HTTPS URL in --server.");
            return false;
        }

        using (client)
        using (var marker = McpHttpClient.TryGetInvocationWorkspaceCredentialClient(server))
        {
            string key;
            try
            {
                key = marker?.ApiKey ?? await QBrainDefaultKey.FetchAsync(client, ct).ConfigureAwait(true);
            }
            catch (HttpRequestException ex)
            {
                var detail = ex.StatusCode is { } status ? $" (HTTP {(int)status})" : string.Empty;
                Error($"Could not obtain a default key from QBrain /api-key{detail}. Check that QBrain is ready on the local server.");
                return false;
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                Error("Timed out waiting for QBrain /api-key.");
                return false;
            }

            client.DefaultRequestHeaders.Add("X-Api-Key", key);
            if (!string.IsNullOrWhiteSpace(marker?.WorkspacePath))
                client.DefaultRequestHeaders.Add("X-Workspace-Path", marker.WorkspacePath);

            var requestBody = JsonSerializer.Serialize(new { workspacePath, name, isEnabled = true });
            try
            {
                const int maxAttempts = 5;
                for (var attempt = 1; ; attempt++)
                {
                    using var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                    using var response = await client.PostAsync(new Uri("/mcpserver/workspace", UriKind.Relative), content, ct).ConfigureAwait(true);
                    if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable && attempt < maxAttempts)
                    {
                        var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                        Warn($"QBrain returned HTTP 503. Retrying registration in {delay.TotalSeconds:0}s.");
                        await Task.Delay(delay, ct).ConfigureAwait(true);
                        continue;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        Error($"QBrain rejected workspace registration with HTTP {(int)response.StatusCode}.");
                        if (marker is null && response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                            Info("Use loopback and verify that QBrain supports default-key registration.");
                        return false;
                    }

                    using var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct).ConfigureAwait(true));
                    if (result.RootElement.ValueKind != JsonValueKind.Object ||
                        !result.RootElement.TryGetProperty("success", out var success) ||
                        success.ValueKind != JsonValueKind.True)
                    {
                        Error("QBrain did not confirm workspace registration.");
                        return false;
                    }

                    Success("Workspace registered on QBrain.");
                    return true;
                }
            }
            catch (JsonException)
            {
                Error("QBrain returned an invalid registration response.");
                return false;
            }
            catch (HttpRequestException)
            {
                Error("The QBrain connection failed during workspace registration.");
                return false;
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                Error("Timed out waiting for QBrain to respond to workspace registration.");
                return false;
            }
        }
    }

    /// <summary>Waits for a file to appear on disk using FileSystemWatcher + polling fallback.</summary>
    private static async Task<bool> WaitForFileAsync(string filePath, TimeSpan timeout)
    {
        if (File.Exists(filePath))
            return true;

        var dir = Path.GetDirectoryName(filePath)!;
        var fileName = Path.GetFileName(filePath);
        using var tcs = new CancellationTokenSource(timeout);

        try
        {
            using var watcher = new FileSystemWatcher(dir, fileName)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.CreationTime,
                EnableRaisingEvents = true,
            };

            var taskCompletion = new TaskCompletionSource<bool>();
            watcher.Created += (_, _) => taskCompletion.TrySetResult(true);

            // Polling fallback (FSW can miss events on some filesystems)
            _ = Task.Run(async () =>
            {
                while (!tcs.Token.IsCancellationRequested)
                {
                    if (File.Exists(filePath))
                    {
                        taskCompletion.TrySetResult(true);
                        return;
                    }

                    await Task.Delay(500, tcs.Token).ConfigureAwait(false);
                }
            }, tcs.Token);

            tcs.Token.Register(() => taskCompletion.TrySetResult(false));
            return await taskCompletion.Task.ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            return File.Exists(filePath);
        }
    }

    /// <summary>
    /// Reads the marker file, verifies its HMAC-SHA256 signature, and performs
    /// a health nonce echo check. Prints success/error via <see cref="CommandHelpers"/>.
    /// </summary>
    private static async Task<bool> ValidateMarkerTrustAsync(string workspacePath, string markerPath)
    {
        using var markerClient = McpHttpClient.FromMarkerOnly(workspacePath);
        if (markerClient is null)
        {
            Error("Marker file could not be parsed.");
            return false;
        }

        // Signature verification
        var lines = File.ReadAllLines(markerPath);
        var markerFields = ParseMarkerFields(lines);
        if (!VerifyMarkerSignature(markerFields, out var sigError))
        {
            Error($"Marker signature INVALID: {sigError}");
            return false;
        }

        Success("Marker signature verified.");

        // Health nonce echo verification
        var nonce = Guid.NewGuid().ToString("N");
        try
        {
            var healthResult = await markerClient.GetAsync<JsonElement>(
                $"/health?nonce={Uri.EscapeDataString(nonce)}").ConfigureAwait(true);
            var echoedNonce = healthResult.TryGetProperty("nonce", out var nonceProp)
                ? nonceProp.GetString() : null;
            if (!string.Equals(echoedNonce, nonce, StringComparison.Ordinal))
            {
                Error("QBrain did not echo the marker validation nonce.");
                return false;
            }

            Success("Health nonce verified.");
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or OperationCanceledException)
        {
            Error("The QBrain health check failed during marker validation.");
            return false;
        }

        Success($"Workspace trusted: {workspacePath}");
        Info($"Marker: {markerPath}");
        return true;
    }

    /// <summary>
    /// Parses the flat and dotted fields from the marker YAML for signature verification.
    /// Returns a dictionary mapping dotted keys (e.g. "endpoints.health") to their string values.
    /// </summary>
    internal static Dictionary<string, string> ParseMarkerFields(string[] lines)
    {
        // The AGENTS-README-FIRST.yaml has this structure:
        //   port: 7147                <- indent 0, top-level field
        //   baseUrl: http://...       <- indent 0, top-level field
        //   endpoints:                <- indent 0, section header (no value)
        //     health: /health         <- indent 2, nested → "endpoints.health"
        //   signature:                <- indent 0, section header (no value)
        //     algorithm: HMAC-SHA256  <- indent 2, nested → "signature.algorithm"
        //     value: 07BD...          <- indent 2, nested → "signature.value"
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string? currentSection = null;

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
                continue;

            var trimmed = line.TrimEnd();
            var indent = trimmed.Length - trimmed.TrimStart().Length;
            trimmed = trimmed.Trim();

            if (!trimmed.Contains(':'))
                continue;

            var colonIdx = trimmed.IndexOf(':');
            var key = trimmed[..colonIdx].Trim();
            var value = trimmed[(colonIdx + 1)..].Trim();

            if (indent == 0)
            {
                if (string.IsNullOrEmpty(value))
                {
                    // Section header at root level (e.g. "endpoints:", "signature:")
                    currentSection = key;
                }
                else
                {
                    // Top-level scalar field (e.g. "port: 7147", "baseUrl: http://...")
                    fields[key] = value;
                    currentSection = null;
                }
            }
            else if (indent == 2 && currentSection is not null)
            {
                if (string.IsNullOrEmpty(value))
                {
                    // Sub-section header (e.g. "fields:" under "signature:") — skip
                    continue;
                }

                // Nested field under the current section
                fields[$"{currentSection}.{key}"] = value;
            }
            // Deeper indentation (indent 4+) is ignored — list items, multi-line values, etc.
        }

        return fields;
    }

    /// <summary>
    /// Verifies the HMAC-SHA256 marker signature using the canonical payload format
    /// from the upstream McpServer MarkerFileService.BuildSignaturePayload implementation.
    /// </summary>
    internal static bool VerifyMarkerSignature(Dictionary<string, string> fields, out string error)
    {
        error = string.Empty;

        if (!fields.TryGetValue("apiKey", out var apiKey) || string.IsNullOrWhiteSpace(apiKey))
        {
            error = "Marker file is missing apiKey.";
            return false;
        }

        if (!fields.TryGetValue("signature.value", out var expectedSignature) || string.IsNullOrWhiteSpace(expectedSignature))
        {
            error = "Marker file is missing signature.value.";
            return false;
        }

        // Build canonical payload matching MarkerFileService.BuildSignaturePayload (lines 288-321)
        string[] signatureFields =
        [
            "signature.canonicalization", "port", "baseUrl", "apiKey", "workspace", "workspacePath",
            "pid", "startedAt", "markerWrittenAtUtc", "serverStartedAtUtc",
            "endpoints.health", "endpoints.swagger", "endpoints.swaggerUi", "endpoints.mcpTransport",
            "endpoints.sessionLog", "endpoints.sessionLogDialog",
            "endpoints.contextSearch", "endpoints.contextPack", "endpoints.contextSources",
            "endpoints.todo", "endpoints.repo", "endpoints.desktop", "endpoints.gitHub",
            "endpoints.tools", "endpoints.workspace", "endpoints.serverStartupUtc",
            "endpoints.markerFileTimestamp",
        ];

        // The server uses the plain key names (without the "signature." prefix for canonicalization)
        var payload = new StringBuilder();
        foreach (var field in signatureFields)
        {
            var lookupKey = field;
            var payloadKey = field;

            // "signature.canonicalization" is stored under key "canonicalization" in the payload
            // but looked up as "signature.canonicalization" in our parsed fields
            if (field == "signature.canonicalization")
                payloadKey = "canonicalization";

            var value = fields.TryGetValue(lookupKey, out var v) ? v : string.Empty;
            payload.Append(payloadKey).Append('=').Append(value.ReplaceLineEndings("\n")).Append('\n');
        }

        fields.TryGetValue("agent_plugins.policy", out var agentPluginsPolicy);
        fields.TryGetValue("agent_plugins.contract_digest", out var agentPluginsContractDigest);
        var hasAgentPluginContract =
            !string.IsNullOrEmpty(agentPluginsPolicy) ||
            !string.IsNullOrEmpty(agentPluginsContractDigest);
        if (hasAgentPluginContract)
        {
            payload.Append("agentPlugins.policy=").Append((agentPluginsPolicy ?? string.Empty).ReplaceLineEndings("\n")).Append('\n');
            payload.Append("agentPlugins.contractDigest=").Append((agentPluginsContractDigest ?? string.Empty).ReplaceLineEndings("\n")).Append('\n');
        }

        var keyBytes = Encoding.UTF8.GetBytes(apiKey);
        var payloadBytes = Encoding.UTF8.GetBytes(payload.ToString());
        using var hmac = new HMACSHA256(keyBytes);
        var computed = Convert.ToHexString(hmac.ComputeHash(payloadBytes));

        if (!string.Equals(computed, expectedSignature, StringComparison.OrdinalIgnoreCase))
        {
            error = $"Computed {computed[..16]}... does not match expected {expectedSignature[..16]}...";
            return false;
        }

        return true;
    }

    private static Command BuildTodoCommand()
    {
        var listCmd = new Command("list", "List TODO items") { s_workspaceOption };
        var sectionOpt = new Option<string?>("--section")
        {
            Description = "Filter by section",
        };
        listCmd.Add(sectionOpt);
        listCmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            var section = parseResult.GetValue(sectionOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, _) =>
            {
                var result = await dispatcher.QueryAsync(new ListTodosQuery { Section = section }).ConfigureAwait(true);
                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "TODO list failed.");
                    return;
                }

                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Title");
                table.AddColumn("Section");
                table.AddColumn("Priority");
                table.AddColumn("Done");

                foreach (var item in result.Value.Items)
                {
                    table.AddRow(
                        Markup.Escape(item.Id),
                        Markup.Escape(item.Title),
                        Markup.Escape(item.Section),
                        Markup.Escape(item.Priority),
                        item.Done ? "[green]✓[/]" : "○");
                }

                AnsiConsole.Write(table);
                Info($"{result.Value.Items.Count} items");
            }).ConfigureAwait(true);
            return 0;
        });

        var todoCmd = new Command("todo", "Manage TODO items") { listCmd };
        return todoCmd;
    }

    private static Command BuildSessionLogCommand()
    {
        var listCmd = new Command("list", "List recent session logs") { s_workspaceOption };
        var limitOpt = new Option<int>("--limit")
        {
            Description = "Max logs to show",
            DefaultValueFactory = _ => 10,
        };
        listCmd.Add(limitOpt);
        listCmd.SetAction(async parseResult =>
        {
            var workspace = parseResult.GetValue(s_workspaceOption);
            var limit = parseResult.GetValue(limitOpt);
            await RunWithDispatcherAsync(workspace, async (_, dispatcher, _) =>
            {
                var result = await dispatcher.QueryAsync(new ListSessionLogsQuery
                {
                    Limit = limit,
                    Offset = 0
                }).ConfigureAwait(true);

                if (!result.IsSuccess || result.Value is null)
                {
                    Error(result.Error ?? "Session log query failed.");
                    return;
                }

                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Source");
                table.AddColumn("Title");
                table.AddColumn("Status");
                table.AddColumn("Updated");

                foreach (var item in result.Value.Items)
                {
                    table.AddRow(
                        Markup.Escape(item.SessionId),
                        Markup.Escape(item.SourceType),
                        Markup.Escape(item.Title),
                        string.Equals(item.Status, "completed", StringComparison.OrdinalIgnoreCase)
                            ? "[green]completed[/]"
                            : $"[yellow]{Markup.Escape(item.Status)}[/]",
                        Markup.Escape(item.LastUpdated ?? string.Empty));
                }

                AnsiConsole.Write(table);
            }).ConfigureAwait(true);
            return 0;
        });

        var slCmd = new Command("session-log", "View session logs") { listCmd };
        slCmd.Aliases.Add("sl");
        return slCmd;
    }

    private static void PrintAgentMutationOutcome(Result<AgentMutationOutcome> result, string successMessage)
    {
        if (!result.IsSuccess || result.Value is null)
        {
            Error(result.Error ?? "Operation failed.");
            return;
        }

        if (result.Value.Success)
        {
            Success(successMessage);
            return;
        }

        Error(result.Value.Error ?? "Operation failed.");
    }
}
