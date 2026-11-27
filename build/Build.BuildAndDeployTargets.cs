using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using McpServerManager.Build;
using Serilog;

partial class Build
{
    private DeploymentResult CreateDeploymentResult(string target, string status, string message, TimeSpan? duration = null)
    {
        return new DeploymentResult
        {
            Target = target,
            Status = status,
            Message = message,
            Duration = duration ?? TimeSpan.Zero
        };
    }

    private static string FormatDeployDuration(TimeSpan duration)
    {
        if (duration.TotalHours >= 1)
        {
            return $"{duration.TotalHours:0.0}h";
        }

        if (duration.TotalMinutes >= 1)
        {
            return $"{duration.TotalMinutes:0.0}m";
        }

        return $"{Math.Max(0.1, duration.TotalSeconds):0.0}s";
    }

    private void LogDeployTargetCompleted(DeploymentResult result, int index, int total)
    {
        var elapsed = FormatDeployDuration(result.Duration);
        var message = $"DeployAll target {index}/{total} finished: {result.Target} => {result.Status} in {elapsed}. {result.Message}";
        if (string.Equals(result.Status, "Failed", StringComparison.OrdinalIgnoreCase))
        {
            Log.Error(message);
        }
        else if (string.Equals(result.Status, "Skipped", StringComparison.OrdinalIgnoreCase))
        {
            Log.Warning(message);
        }
        else
        {
            Log.Information(message);
        }

        Console.Out.Flush();
        Console.Error.Flush();
    }

    private DeploymentResult RunDeploySelection(string selection, int index, int total, string? packageVersionOverride = null)
    {
        Log.Information($"DeployAll target {index}/{total} starting: {selection}");
        Console.Out.Flush();

        var stopwatch = Stopwatch.StartNew();
        DeploymentResult result;
        switch (selection)
        {
            case "Director":
                result = DeployDirectorCore(packageVersionOverride);
                break;
            case "WebUi":
                result = DeployWebUiCore(packageVersionOverride);
                break;
            case "AndroidPhone":
                result = DeployAndroidSelection("AndroidPhone", false, AndroidPhoneSerial);
                break;
            case "AndroidEmulator":
                result = DeployAndroidSelection("AndroidEmulator", true, AndroidEmulatorSerial);
                break;
            case "DesktopMsix":
                result = DeployDesktopMsixCore();
                break;
            case "DesktopDeb":
                result = DeployDesktopDebCore();
                break;
            default:
                result = CreateDeploymentResult(selection, "Failed", $"Unsupported deploy selection '{selection}'.");
                break;
        }

        stopwatch.Stop();
        result = CreateDeploymentResult(result.Target, result.Status, result.Message, stopwatch.Elapsed);
        LogDeployTargetCompleted(result, index, total);
        return result;
    }

    private bool ShouldExecuteAction(string description)
    {
        if (!WhatIf)
        {
            return true;
        }

        Log.Warning($"[WhatIf] {description}");
        return false;
    }

    private string PowerShellBool(bool value)
    {
        return value ? "$true" : "$false";
    }

    private List<string> ParseDeploySelections()
    {
        var selections = new List<string>();
        if (string.IsNullOrWhiteSpace(DeploySelection))
        {
            selections.Add("All");
        }
        else
        {
            foreach (var segment in Regex.Split(DeploySelection, @"[\s,;]+"))
            {
                if (string.IsNullOrWhiteSpace(segment))
                {
                    continue;
                }

                selections.Add(segment.Trim());
            }
        }

        if (selections.Any(x => string.Equals(x, "All", StringComparison.OrdinalIgnoreCase)))
        {
            return new List<string>
            {
                "Director",
                "WebUi",
                "AndroidPhone",
                "AndroidEmulator",
                "DesktopMsix",
                "DesktopDeb"
            };
        }

        return selections;
    }

    private static bool IsDotnetToolDeploySelection(string selection)
        => string.Equals(selection, "Director", StringComparison.OrdinalIgnoreCase)
           || string.Equals(selection, "WebUi", StringComparison.OrdinalIgnoreCase);

    private string? ResolveDeployAllDotnetToolPackageVersionOverride(IReadOnlyCollection<string> selections)
    {
        if (!selections.Any(IsDotnetToolDeploySelection))
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(PackageVersion))
        {
            return ResolveVersionDetails(PackageVersion).SemVer;
        }

        if (!SkipVersionBump)
        {
            var bumpedVersion = RunBumpGitVersionPatch();
            if (WhatIf)
            {
                return ResolveVersionDetails(bumpedVersion).SemVer;
            }
        }

        return ResolveVersionDetails(PackageVersion).SemVer;
    }

    private void ShowDeploySummary(List<DeploymentResult> results)
    {
        Log.Information("Deployment summary");
        foreach (var result in results)
        {
            var duration = result.Duration == TimeSpan.Zero ? string.Empty : $" ({FormatDeployDuration(result.Duration)})";
            Log.Information($"{result.Target}: {result.Status}{duration} - {result.Message}");
        }

        var successCount = results.Count(x => x.Status == "Success");
        var whatIfCount = results.Count(x => x.Status == "WhatIf");
        var skippedCount = results.Count(x => x.Status == "Skipped");
        var failedCount = results.Count(x => x.Status == "Failed");
        var totalDuration = TimeSpan.FromTicks(results.Sum(x => x.Duration.Ticks));
        Log.Information($"Success={successCount}  WhatIf={whatIfCount}  Skipped={skippedCount}  Failed={failedCount}  Elapsed={FormatDeployDuration(totalDuration)}");
    }

    private string ExecuteDotnetToolPipeline(
        string projectPath,
        string toolId,
        string toolCommand,
        string nupkgDirectory,
        bool installAfterPack,
        bool skipVersionBumpValue,
        bool skipProcessStopValue,
        string? packageVersionOverride = null)
    {
        if (!File.Exists(projectPath))
        {
            throw new FileNotFoundException($"Project not found: {projectPath}");
        }

        if (!skipVersionBumpValue && string.IsNullOrWhiteSpace(packageVersionOverride))
        {
            RunBumpGitVersionPatch();
        }

        var version = ResolveVersionDetails(string.IsNullOrWhiteSpace(packageVersionOverride) ? PackageVersion : packageVersionOverride);
        if (!skipProcessStopValue && !string.IsNullOrWhiteSpace(toolCommand) && !WhatIf)
        {
            foreach (var process in Process.GetProcesses())
            {
                try
                {
                    if (!string.Equals(process.ProcessName, toolCommand, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    process.Kill(true);
                }
                catch
                {
                }
            }
        }

        var outputDirectory = Path.IsPathRooted(nupkgDirectory) ? nupkgDirectory : Path.Combine(RepoRootPath, nupkgDirectory);
        EnsureDirectoryExists(outputDirectory);

        var targetFramework = ResolveTargetFramework(projectPath, "net10.0");
        var toolTargetFramework = ResolveDotnetToolPackageTargetFramework(targetFramework);
        var publishDirectory = Path.Combine(Path.GetDirectoryName(projectPath)!, "bin", Configuration, targetFramework, "publish");
        var projectDocument = XDocument.Load(projectPath);
        var propertyGroups = projectDocument.Root?.Elements().Where(x => x.Name.LocalName == "PropertyGroup").ToList() ?? new List<XElement>();
        var description = toolId;
        var authors = "SharpNinja";
        var assemblyName = Path.GetFileNameWithoutExtension(projectPath);
        var toolCommandName = toolCommand;

        foreach (var propertyGroup in propertyGroups)
        {
            foreach (var element in propertyGroup.Elements())
            {
                switch (element.Name.LocalName)
                {
                    case "Description" when !string.IsNullOrWhiteSpace(element.Value):
                        description = element.Value.Trim();
                        break;
                    case "Authors" when !string.IsNullOrWhiteSpace(element.Value):
                        authors = element.Value.Trim();
                        break;
                    case "AssemblyName" when !string.IsNullOrWhiteSpace(element.Value):
                        assemblyName = element.Value.Trim();
                        break;
                    case "ToolCommandName" when !string.IsNullOrWhiteSpace(element.Value):
                        toolCommandName = element.Value.Trim();
                        break;
                }
            }
        }

        var dotnetToolSettingsPath = Path.Combine(publishDirectory, "DotnetToolSettings.xml");
        var nuspecPath = Path.Combine(outputDirectory, $"{toolId}.nuspec");
        var nupkgPath = Path.Combine(outputDirectory, $"{toolId}.{version.SemVer}.nupkg");

        if (!ShouldExecuteAction($"Publish and pack {toolId} ({Configuration})"))
        {
            return nupkgPath;
        }

        if (installAfterPack)
        {
            InvokeDotNet(new List<string> { "tool", "uninstall", "--global", toolId }, RepoRootPath, false);
        }

        // Publish -o does not delete files it no longer copies. SkipUnchangedFiles
        // also keeps a destination DLL that is newer than the resolved package.
        // That left a System.CommandLine build beside a director binary compiled
        // against a different contract, so every command threw MissingMethodException.
        ClearDirectory(publishDirectory);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                projectPath,
                "-c",
                Configuration,
                "-o",
                publishDirectory
            },
            RepoRootPath);
        if (string.Equals(toolId, "SharpNinja.McpServer.Director", StringComparison.OrdinalIgnoreCase))
        {
            CommandLinePublishGuard.EnsureCompatible(Path.Combine(publishDirectory, "System.CommandLine.dll"));
        }

        var entryPoint = $"{assemblyName}.dll";
        var runner = "dotnet";
        if (targetFramework.Contains("-windows", StringComparison.OrdinalIgnoreCase)
            && File.Exists(Path.Combine(publishDirectory, $"{assemblyName}.exe")))
        {
            entryPoint = $"{assemblyName}.exe";
            runner = "executable";
        }

        File.WriteAllText(
            dotnetToolSettingsPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <DotNetCliTool Version="2">
               <Commands>
                 <Command Name="{toolCommandName}" EntryPoint="{entryPoint}" Runner="{runner}" />
               </Commands>
             </DotNetCliTool>
             """,
            new UTF8Encoding(false));

        File.WriteAllText(
            nuspecPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <package xmlns="http://schemas.microsoft.com/packaging/2012/06/nuspec.xsd">
               <metadata>
                 <id>{toolId}</id>
                 <version>{version.SemVer}</version>
                 <authors>{authors}</authors>
                 <description>{description}</description>
                 <packageTypes>
                   <packageType name="DotnetTool" />
                 </packageTypes>
                </metadata>
                <files>
                  <file src="{publishDirectory}\**" target="tools/{toolTargetFramework}/any" />
                </files>
              </package>
             """,
            new UTF8Encoding(false));

        if (File.Exists(nupkgPath))
        {
            File.Delete(nupkgPath);
        }

        var supportsDotNetToolPack = propertyGroups
            .SelectMany(group => group.Elements())
            .Any(element =>
                string.Equals(element.Name.LocalName, "PackAsTool", StringComparison.OrdinalIgnoreCase) &&
                bool.TryParse(element.Value.Trim(), out var enabled) &&
                enabled);

        if (CommandExists("nuget"))
        {
            InvokeProcess("nuget", new List<string> { "pack", nuspecPath, "-OutputDirectory", outputDirectory, "-NoPackageAnalysis" }, RepoRootPath, true);
        }
        else if (supportsDotNetToolPack)
        {
            InvokeDotNet(
                new List<string>
                {
                    "pack",
                    projectPath,
                    "-c",
                    Configuration,
                    "-o",
                    outputDirectory,
                    "/p:PackageVersion=" + version.SemVer,
                    "/p:Version=" + version.SemVer,
                    "/p:AssemblyVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                    "/p:FileVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                    "/p:InformationalVersion=" + version.SemVer
                },
                RepoRootPath,
                true);
        }
        else
        {
            throw new InvalidOperationException($"nuget.exe was not found in PATH and {Path.GetFileName(projectPath)} does not declare PackAsTool for dotnet pack fallback.");
        }

        if (installAfterPack)
        {
            InvokeDotNet(
                new List<string>
                {
                    "tool",
                    "install",
                    "--global",
                    toolId,
                    "--add-source",
                    outputDirectory,
                    "--version",
                    version.SemVer
                },
                RepoRootPath);
        }

        return nupkgPath;
    }

    /// <summary>
    /// Builds one portable <c>director</c> tool package containing the generic launcher
    /// and the Windows and Linux Director payloads.
    /// </summary>
    /// <param name="nupkgDirectory">Directory that receives the generated package.</param>
    /// <param name="installAfterPack">Whether to replace the installed global tool after packing.</param>
    /// <param name="skipVersionBumpValue">Whether the GitVersion patch bump is skipped.</param>
    /// <param name="skipProcessStopValue">Whether running Director processes are left running.</param>
    /// <param name="packageVersionOverride">Optional explicit package version.</param>
    /// <returns>The absolute path of the generated NuGet package.</returns>
    /// <remarks>
    /// Change log: 2026-11-16 — FR-DIRECTOR-001, TR-DIRECTOR-TOOL-001, TEST-DIRECTOR-001;
    /// AC-DIRECTOR-PACKAGE, AC-DIRECTOR-WINDOWS-LINUX, and AC-DIRECTOR-DEPLOY.
    /// Director pack, deploy, and publish paths now produce one package with a portable
    /// launcher and framework-dependent Windows and Linux x64 apphosts.
    /// Change log: 2026-11-26 (FR-DIRECTOR-001, AC-DIRECTOR-PACKAGE, TEST-DIRECTOR-001, AC-DIRECTOR-DEPLOY).
    /// Include the declared MIT license expression and the Director README in the NuGet package.
    /// </remarks>
    private string ExecuteDirectorToolPipeline(
        string nupkgDirectory,
        bool installAfterPack,
        bool skipVersionBumpValue,
        bool skipProcessStopValue,
        string? packageVersionOverride = null)
    {
        const string toolId = "SharpNinja.McpServer.Director";
        const string toolCommand = "director";
        const string toolTargetFramework = "net10.0";

        var launcherProjectPath = Path.Combine(
            RepoRootPath,
            "src",
            "McpServerManager.Director.Tool",
            "McpServerManager.Director.Tool.csproj");
        var directorProjectPath = Path.Combine(
            RepoRootPath,
            "src",
            "McpServerManager.Director",
            "McpServerManager.Director.csproj");

        foreach (var projectPath in new[] { launcherProjectPath, directorProjectPath })
        {
            if (!File.Exists(projectPath))
            {
                throw new FileNotFoundException($"Project not found: {projectPath}", projectPath);
            }
        }

        if (!skipVersionBumpValue && string.IsNullOrWhiteSpace(packageVersionOverride))
        {
            RunBumpGitVersionPatch();
        }

        var version = ResolveVersionDetails(
            string.IsNullOrWhiteSpace(packageVersionOverride) ? PackageVersion : packageVersionOverride);
        var outputDirectory = Path.IsPathRooted(nupkgDirectory)
            ? nupkgDirectory
            : Path.Combine(RepoRootPath, nupkgDirectory);
        var packageRoot = Path.Combine(RepoRootPath, "artifacts", "director-tool", Configuration);
        var launcherDirectory = Path.Combine(packageRoot, "launcher");
        var windowsDirectory = Path.Combine(packageRoot, "runtimes", "win-x64");
        var linuxDirectory = Path.Combine(packageRoot, "runtimes", "linux-x64");
        var dotnetToolSettingsPath = Path.Combine(launcherDirectory, "DotnetToolSettings.xml");
        var readmePath = Path.Combine(Path.GetDirectoryName(directorProjectPath)!, "README.md");
        var nuspecPath = Path.Combine(outputDirectory, $"{toolId}.nuspec");
        var nupkgPath = Path.Combine(outputDirectory, $"{toolId}.{version.SemVer}.nupkg");

        EnsureDirectoryExists(outputDirectory);
        if (!ShouldExecuteAction($"Publish and pack {toolId} for Windows and Linux ({Configuration})"))
        {
            return nupkgPath;
        }

        if (!skipProcessStopValue)
        {
            foreach (var process in Process.GetProcessesByName(toolCommand))
            {
                try
                {
                    process.Kill(true);
                }
                catch
                {
                }
                finally
                {
                    process.Dispose();
                }
            }
        }

        ClearDirectory(packageRoot);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                launcherProjectPath,
                "-c",
                Configuration,
                "--no-self-contained",
                "-o",
                launcherDirectory
            },
            RepoRootPath);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                directorProjectPath,
                "-c",
                Configuration,
                "-r",
                "win-x64",
                "--self-contained",
                "false",
                "-o",
                windowsDirectory
            },
            RepoRootPath);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                directorProjectPath,
                "-c",
                Configuration,
                "-r",
                "linux-x64",
                "--self-contained",
                "false",
                "-o",
                linuxDirectory
            },
            RepoRootPath);

        CommandLinePublishGuard.EnsureCompatible(Path.Combine(windowsDirectory, "System.CommandLine.dll"));
        CommandLinePublishGuard.EnsureCompatible(Path.Combine(linuxDirectory, "System.CommandLine.dll"));

        var launcherPath = Path.Combine(launcherDirectory, "McpServerManager.Director.Tool.dll");
        var windowsExecutablePath = Path.Combine(windowsDirectory, "director.exe");
        var linuxExecutablePath = Path.Combine(linuxDirectory, "director");
        foreach (var payloadPath in new[] { launcherPath, windowsExecutablePath, linuxExecutablePath })
        {
            if (!File.Exists(payloadPath))
            {
                throw new FileNotFoundException($"Director tool payload was not created: {payloadPath}", payloadPath);
            }
        }

        File.WriteAllText(
            dotnetToolSettingsPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <DotNetCliTool Version="2">
               <Commands>
                 <Command Name="{toolCommand}" EntryPoint="McpServerManager.Director.Tool.dll" Runner="dotnet" />
               </Commands>
             </DotNetCliTool>
             """,
            new UTF8Encoding(false));

        File.WriteAllText(
            nuspecPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <package xmlns="http://schemas.microsoft.com/packaging/2012/06/nuspec.xsd">
               <metadata>
                 <id>{toolId}</id>
                 <version>{version.SemVer}</version>
                 <authors>SharpNinja</authors>
                 <description>Cross-platform QBrain.AI Director tool for Windows and Linux.</description>
                  <license type="expression">MIT</license>
                  <readme>README.md</readme>
                 <packageTypes>
                   <packageType name="DotnetTool" />
                 </packageTypes>
               </metadata>
               <files>
                 <file src="{launcherDirectory}\**" target="tools/{toolTargetFramework}/any" />
                 <file src="{windowsDirectory}\**" target="tools/{toolTargetFramework}/any/runtimes/win-x64" />
                 <file src="{linuxDirectory}\**" target="tools/{toolTargetFramework}/any/runtimes/linux-x64" />
                  <file src="{System.Security.SecurityElement.Escape(readmePath)}" target="" />
               </files>
             </package>
             """,
            new UTF8Encoding(false));

        if (!CommandExists("nuget"))
        {
            throw new InvalidOperationException(
                "nuget.exe is required to pack the multi-platform SharpNinja.McpServer.Director tool payload.");
        }

        if (File.Exists(nupkgPath))
        {
            File.Delete(nupkgPath);
        }

        InvokeProcess(
            "nuget",
            new List<string> { "pack", nuspecPath, "-OutputDirectory", outputDirectory, "-NoPackageAnalysis" },
            RepoRootPath,
            true);

        if (installAfterPack)
        {
            InvokeDotNet(new List<string> { "tool", "uninstall", "--global", toolId }, RepoRootPath, false);
            InvokeDotNet(
                new List<string>
                {
                    "tool",
                    "install",
                    "--global",
                    toolId,
                    "--add-source",
                    outputDirectory,
                    "--version",
                    version.SemVer
                },
                RepoRootPath);
        }

        return nupkgPath;
    }

    /// <summary>
    /// Builds one portable <c>mcp-web</c> tool package containing the generic launcher,
    /// the Windows Hybrid payload, and the Linux Web payload.
    /// </summary>
    /// <param name="nupkgDirectory">Directory that receives the generated package.</param>
    /// <param name="installAfterPack">Whether to replace the installed global tool after packing.</param>
    /// <param name="skipVersionBumpValue">Whether the GitVersion patch bump is skipped.</param>
    /// <param name="packageVersionOverride">Optional explicit package version.</param>
    /// <returns>The absolute path of the generated NuGet package.</returns>
    private string ExecuteWebUiToolPipeline(
        string nupkgDirectory,
        bool installAfterPack,
        bool skipVersionBumpValue,
        string? packageVersionOverride = null)
    {
        const string toolId = "SharpNinja.McpServer.Web";
        const string toolCommand = "mcp-web";
        const string toolTargetFramework = "net10.0";

        var launcherProjectPath = Path.Combine(
            RepoRootPath,
            "src",
            "McpServerManager.Web.Tool",
            "McpServerManager.Web.Tool.csproj");
        var windowsProjectPath = Path.Combine(
            RepoRootPath,
            "src",
            "McpServerManager.Web.Hybrid",
            "McpServerManager.Web.Hybrid.csproj");
        var linuxProjectPath = Path.Combine(
            RepoRootPath,
            "src",
            "McpServerManager.Web",
            "McpServerManager.Web.csproj");

        foreach (var projectPath in new[] { launcherProjectPath, windowsProjectPath, linuxProjectPath })
        {
            if (!File.Exists(projectPath))
            {
                throw new FileNotFoundException($"Project not found: {projectPath}", projectPath);
            }
        }

        if (!skipVersionBumpValue && string.IsNullOrWhiteSpace(packageVersionOverride))
        {
            RunBumpGitVersionPatch();
        }

        var version = ResolveVersionDetails(
            string.IsNullOrWhiteSpace(packageVersionOverride) ? PackageVersion : packageVersionOverride);
        var outputDirectory = Path.IsPathRooted(nupkgDirectory)
            ? nupkgDirectory
            : Path.Combine(RepoRootPath, nupkgDirectory);
        var packageRoot = Path.Combine(RepoRootPath, "artifacts", "mcp-web-tool", Configuration);
        var launcherDirectory = Path.Combine(packageRoot, "launcher");
        var windowsDirectory = Path.Combine(packageRoot, "runtimes", "win-x64");
        var linuxDirectory = Path.Combine(packageRoot, "runtimes", "linux-x64");
        var dotnetToolSettingsPath = Path.Combine(launcherDirectory, "DotnetToolSettings.xml");
        var nuspecPath = Path.Combine(outputDirectory, $"{toolId}.nuspec");
        var nupkgPath = Path.Combine(outputDirectory, $"{toolId}.{version.SemVer}.nupkg");

        EnsureDirectoryExists(outputDirectory);
        if (!ShouldExecuteAction($"Publish and pack {toolId} for Windows and Linux ({Configuration})"))
        {
            return nupkgPath;
        }

        ClearDirectory(packageRoot);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                launcherProjectPath,
                "-c",
                Configuration,
                "--no-self-contained",
                "-o",
                launcherDirectory
            },
            RepoRootPath);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                windowsProjectPath,
                "-c",
                Configuration,
                "-r",
                "win-x64",
                "--self-contained",
                "false",
                "-o",
                windowsDirectory
            },
            RepoRootPath);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                linuxProjectPath,
                "-c",
                Configuration,
                "-r",
                "linux-x64",
                "--self-contained",
                "false",
                "-o",
                linuxDirectory
            },
            RepoRootPath);

        var launcherPath = Path.Combine(launcherDirectory, "McpServerManager.Web.Tool.dll");
        var windowsExecutablePath = Path.Combine(windowsDirectory, "McpServerManager.Web.Hybrid.exe");
        var linuxExecutablePath = Path.Combine(linuxDirectory, "McpServerManager.Web");
        foreach (var payloadPath in new[] { launcherPath, windowsExecutablePath, linuxExecutablePath })
        {
            if (!File.Exists(payloadPath))
            {
                throw new FileNotFoundException($"Web tool payload was not created: {payloadPath}", payloadPath);
            }
        }

        File.WriteAllText(
            dotnetToolSettingsPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <DotNetCliTool Version="2">
               <Commands>
                 <Command Name="{toolCommand}" EntryPoint="McpServerManager.Web.Tool.dll" Runner="dotnet" />
               </Commands>
             </DotNetCliTool>
             """,
            new UTF8Encoding(false));

        File.WriteAllText(
            nuspecPath,
            $"""
             <?xml version="1.0" encoding="utf-8"?>
             <package xmlns="http://schemas.microsoft.com/packaging/2012/06/nuspec.xsd">
               <metadata>
                 <id>{toolId}</id>
                 <version>{version.SemVer}</version>
                 <authors>SharpNinja</authors>
                 <description>Cross-platform QBrain.AI Manager Web UI tool for Windows and Linux.</description>
                 <packageTypes>
                   <packageType name="DotnetTool" />
                 </packageTypes>
               </metadata>
               <files>
                 <file src="{launcherDirectory}\**" target="tools/{toolTargetFramework}/any" />
                 <file src="{windowsDirectory}\**" target="tools/{toolTargetFramework}/any/runtimes/win-x64" />
                 <file src="{linuxDirectory}\**" target="tools/{toolTargetFramework}/any/runtimes/linux-x64" />
               </files>
             </package>
             """,
            new UTF8Encoding(false));

        if (!CommandExists("nuget"))
        {
            throw new InvalidOperationException(
                "nuget.exe is required to pack the multi-platform SharpNinja.McpServer.Web tool payload.");
        }

        if (File.Exists(nupkgPath))
        {
            File.Delete(nupkgPath);
        }

        InvokeProcess(
            "nuget",
            new List<string> { "pack", nuspecPath, "-OutputDirectory", outputDirectory, "-NoPackageAnalysis" },
            RepoRootPath,
            true);

        if (installAfterPack)
        {
            InvokeDotNet(new List<string> { "tool", "uninstall", "--global", toolId }, RepoRootPath, false);
            InvokeDotNet(
                new List<string>
                {
                    "tool",
                    "install",
                    "--global",
                    toolId,
                    "--add-source",
                    outputDirectory,
                    "--version",
                    version.SemVer
                },
                RepoRootPath);
        }

        return nupkgPath;
    }

    private static string ResolveDotnetToolPackageTargetFramework(string targetFramework)
    {
        if (string.IsNullOrWhiteSpace(targetFramework))
            return "net10.0";

        var windowsQualifierIndex = targetFramework.IndexOf("-windows", StringComparison.OrdinalIgnoreCase);
        return windowsQualifierIndex > 0
            ? targetFramework[..windowsQualifierIndex]
            : targetFramework;
    }

    private string BuildAndroidPackageCore()
    {
        var projectPath = Path.Combine(RepoRootPath, "src", "McpServerManager.Android", "McpServerManager.Android.csproj");
        var targetFramework = ResolveTargetFramework(projectPath, "net10.0-android");
        var version = ResolveVersionDetails(PackageVersion);
        var artifactsDirectory = ArtifactsDirectoryPath;
        EnsureDirectoryExists(artifactsDirectory);
        ApplyMarkdownAvaloniaLinuxPatchIfNeeded();

        var signingArguments = new List<string>();
        var keystoreBase64 = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_BASE64");
        if (!string.IsNullOrWhiteSpace(keystoreBase64))
        {
            var signingDirectory = Path.Combine(artifactsDirectory, "android-signing");
            EnsureDirectoryExists(signingDirectory);
            var keystorePath = Path.Combine(signingDirectory, "release.keystore");
            File.WriteAllBytes(keystorePath, Convert.FromBase64String(keystoreBase64));

            var keyAlias = Environment.GetEnvironmentVariable("ANDROID_KEY_ALIAS") ?? string.Empty;
            var storePassword = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PASSWORD") ?? string.Empty;
            var keyPassword = Environment.GetEnvironmentVariable("ANDROID_KEY_PASSWORD") ?? string.Empty;
            signingArguments.Add($"/p:AndroidSigningKeyStore={keystorePath}");
            signingArguments.Add($"/p:AndroidSigningKeyAlias={keyAlias}");
            signingArguments.Add($"/p:AndroidSigningStorePass={storePassword}");
            signingArguments.Add($"/p:AndroidSigningKeyPass={keyPassword}");
        }

        var destinationApk = Path.Combine(artifactsDirectory, $"McpServerManager-{version.SemVer}.apk");
        if (!ShouldExecuteAction($"Build Android APK {version.SemVer}"))
        {
            return destinationApk;
        }

        var publishArguments = new List<string>
        {
            "publish",
            projectPath,
            "/p:Version=" + version.SemVer,
            "/p:AssemblyVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
            "/p:FileVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
            "/p:InformationalVersion=" + version.SemVer,
            "-c",
            Configuration,
            "-f",
            targetFramework,
            "/p:ApplicationVersion=" + version.VersionCode.ToString(CultureInfo.InvariantCulture),
            "/p:ApplicationDisplayVersion=" + version.SemVer
        };
        publishArguments.AddRange(signingArguments);

        InvokeDotNet(publishArguments, RepoRootPath);

        var releaseDirectory = Path.Combine(Path.GetDirectoryName(projectPath)!, "bin", Configuration);
        var apkCandidates = Directory.GetFiles(releaseDirectory, "*-Signed.apk", SearchOption.AllDirectories)
            .Concat(Directory.GetFiles(releaseDirectory, "*.apk", SearchOption.AllDirectories))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .ToList();
        if (apkCandidates.Count == 0)
        {
            throw new FileNotFoundException("No Android APK was found after publish.");
        }

        File.Copy(apkCandidates[0], destinationApk, true);
        WriteJsonToConsole(new
        {
            path = destinationApk,
            sha256 = ComputeSha256(destinationApk),
            size = new FileInfo(destinationApk).Length
        });

        return destinationApk;
    }

    private void DeployAndroidCore(string deviceSerial)
    {
        var projectPath = Path.Combine(RepoRootPath, "src", "McpServerManager.Android", "McpServerManager.Android.csproj");
        var targetFramework = ResolveTargetFramework(projectPath, "net10.0-android");
        var version = ResolveVersionDetails(PackageVersion);

        if (!ShouldExecuteAction($"Deploy Android app to {deviceSerial}"))
        {
            return;
        }

        var devices = InvokeProcess(ResolveAdbPath(), new List<string> { "devices", "-l" }, RepoRootPath, true);
        foreach (var line in devices.StandardOutputLines)
        {
            Log.Information(line);
        }

        InvokeDotNet(
            new List<string>
            {
                "build",
                projectPath,
                "-t:Install",
                "-f",
                targetFramework,
                "-c",
                Configuration,
                $"-p:AdbTarget=-s {deviceSerial}",
                "/p:Version=" + version.SemVer,
                "/p:AssemblyVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                "/p:FileVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                "/p:InformationalVersion=" + version.SemVer,
                "/p:ApplicationVersion=" + version.VersionCode.ToString(CultureInfo.InvariantCulture),
                "/p:ApplicationDisplayVersion=" + version.SemVer
            },
            RepoRootPath);
    }

    private string BuildDesktopMsixCore(bool installAfterBuild)
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new InvalidOperationException("MSIX packaging is only available on Windows.");
        }

        if (installAfterBuild && !IsWindowsAdministrator())
        {
            return BuildDesktopMsixWithElevation();
        }

        return BuildDesktopMsixCoreNative(installAfterBuild);
    }

    private string BuildDesktopDebCore(bool installAfterBuild)
    {
        var version = ResolveVersionDetails(PackageVersion);
        var outputDirectory = ResolveOutputDirectory();
        var runtimeId = ResolveDesktopDebRid();
        EnsureDirectoryExists(outputDirectory);

        var projectPath = Path.Combine(RepoRootPath, "src", "McpServerManager.Desktop", "McpServerManager.Desktop.csproj");
        var publishDirectory = Path.Combine(outputDirectory, "publish-linux");
        var debStagingDirectory = Path.Combine(outputDirectory, "deb-staging");
        var debFilePath = Path.Combine(outputDirectory, $"mcpservermanager_{version.SemVer}_amd64.deb");
        var applicationDirectory = Path.Combine(debStagingDirectory, "opt", "mcpservermanager");

        if (!ShouldExecuteAction($"Build desktop DEB {version.SemVer}"))
        {
            return debFilePath;
        }

        ApplyMarkdownAvaloniaLinuxPatchIfNeeded();

        if (!NoBuild)
        {
            EnsureDirectoryExists(publishDirectory);
            InvokeDotNet(
                new List<string>
                {
                    "publish",
                    projectPath,
                    "-c",
                    Configuration,
                    "-r",
                    runtimeId,
                    "-f",
                    "net10.0",
                    "--self-contained",
                    "true",
                    "-p:PublishSingleFile=true",
                    "-p:IncludeNativeLibrariesForSelfExtract=true",
                    "-o",
                    publishDirectory
                },
                RepoRootPath);
        }

        if (!Directory.Exists(publishDirectory))
        {
            throw new DirectoryNotFoundException($"Publish output not found at {publishDirectory}");
        }

        ClearDirectory(debStagingDirectory);
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "DEBIAN"));
        EnsureDirectoryExists(applicationDirectory);
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "usr", "bin"));
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "usr", "share", "applications"));
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "128x128", "apps"));
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "256x256", "apps"));
        EnsureDirectoryExists(Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "512x512", "apps"));

        CopyDirectoryContents(publishDirectory, applicationDirectory);

        var executableName = "McpServerManager.Desktop";
        var expectedExecutablePath = Path.Combine(applicationDirectory, executableName);
        if (!File.Exists(expectedExecutablePath))
        {
            var firstExecutable = Directory.GetFiles(applicationDirectory)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
            if (string.IsNullOrWhiteSpace(firstExecutable))
            {
                throw new FileNotFoundException("Could not determine the desktop executable in publish output.");
            }

            executableName = Path.GetFileName(firstExecutable);
        }

        File.WriteAllText(
            Path.Combine(debStagingDirectory, "usr", "share", "applications", "mcpservermanager.desktop"),
            $"""
             [Desktop Entry]
             Name=McpServerManager
             Comment=Browse and analyze Copilot request/session logs
             Exec=/opt/mcpservermanager/{executableName}
             Icon=mcpservermanager
             Terminal=false
             Type=Application
             Categories=Development;Utility;
             StartupWMClass=McpServerManager.Desktop
             """,
            new UTF8Encoding(false));

        var controlFilePath = Path.Combine(debStagingDirectory, "DEBIAN", "control");
        var installedSizeKb = Directory.GetFiles(applicationDirectory, "*", SearchOption.AllDirectories)
            .Select(path => new FileInfo(path).Length)
            .Sum(length => length) / 1024;
        File.WriteAllText(
            controlFilePath,
            string.Join(
                "\n",
                new[]
                {
                    "Package: mcpservermanager",
                    $"Version: {version.SemVer}",
                    "Section: devel",
                    "Priority: optional",
                    "Architecture: amd64",
                    $"Installed-Size: {installedSizeKb}",
                    "Maintainer: sharpninja <ninja@thesharp.ninja>",
                    "Description: McpServerManager Desktop",
                    " Avalonia desktop app for browsing, searching, and analyzing",
                    " Copilot request/session logs. Supports portrait and landscape",
                    " layouts with tree view, markdown/JSON viewer, and search history.",
                    "Homepage: https://github.com/sharpninja/McpServerManager",
                    string.Empty
                }),
            new UTF8Encoding(false));

        File.WriteAllText(
            Path.Combine(debStagingDirectory, "DEBIAN", "postinst"),
            "#!/bin/sh\nset -e\nupdate-desktop-database /usr/share/applications 2>/dev/null || true\ngtk-update-icon-cache /usr/share/icons/hicolor 2>/dev/null || true\n",
            new UTF8Encoding(false));
        File.WriteAllText(
            Path.Combine(debStagingDirectory, "DEBIAN", "postrm"),
            "#!/bin/sh\nset -e\nupdate-desktop-database /usr/share/applications 2>/dev/null || true\ngtk-update-icon-cache /usr/share/icons/hicolor 2>/dev/null || true\n",
            new UTF8Encoding(false));

        var iconDirectory = Path.Combine(RepoRootPath, "src", "McpServerManager.Core", "Assets");
        var iconTargets = new Dictionary<string, string>
        {
            [Path.Combine(iconDirectory, "logo-128.png")] = Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "128x128", "apps", "mcpservermanager.png"),
            [Path.Combine(iconDirectory, "logo-256.png")] = Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "256x256", "apps", "mcpservermanager.png"),
            [Path.Combine(iconDirectory, "logo-512.png")] = Path.Combine(debStagingDirectory, "usr", "share", "icons", "hicolor", "512x512", "apps", "mcpservermanager.png")
        };

        foreach (var pair in iconTargets)
        {
            if (File.Exists(pair.Key))
            {
                File.Copy(pair.Key, pair.Value, true);
            }
        }

        if (OperatingSystem.IsWindows())
        {
            var distro = ResolveWslDistroName(WslDistro);
            var wslDebRootSource = ConvertToWslPath(distro, debStagingDirectory);
            var wslDebPath = ConvertToWslPath(distro, debFilePath);
            var wslBuildRoot = $"/tmp/mcpservermanager-deb-{Guid.NewGuid():N}";
            var wslDebRoot = $"{wslBuildRoot}/package";
            var wslTempDebPath = $"{wslBuildRoot}/{Path.GetFileName(debFilePath)}";
            var wslDebRootSourceContents = $"{wslDebRootSource}/.";
            var wslControlDirectory = $"{wslDebRoot}/DEBIAN";
            var wslControlPath = $"{wslControlDirectory}/control";
            var wslAppExecutablePath = $"{wslDebRoot}/opt/mcpservermanager/{executableName}";
            var wslPostinstPath = $"{wslControlDirectory}/postinst";
            var wslPostrmPath = $"{wslControlDirectory}/postrm";

            // Build the Debian package inside the Linux filesystem so dpkg-deb sees valid Unix permissions.
            InvokeWslCommand(distro, $"rm -rf {QuoteBashLiteral(wslBuildRoot)} && mkdir -p {QuoteBashLiteral(wslDebRoot)} && cp -a {QuoteBashLiteral(wslDebRootSourceContents)} {QuoteBashLiteral(wslDebRoot)}/");
            InvokeWslCommand(distro, $"chmod 0755 {QuoteBashLiteral(wslControlDirectory)} && chmod 0644 {QuoteBashLiteral(wslControlPath)} && chmod 0755 {QuoteBashLiteral(wslPostinstPath)} {QuoteBashLiteral(wslPostrmPath)} {QuoteBashLiteral(wslAppExecutablePath)}");
            InvokeWslCommand(distro, $"dpkg-deb --build --root-owner-group {QuoteBashLiteral(wslDebRoot)} {QuoteBashLiteral(wslTempDebPath)}");
            InvokeWslCommand(distro, $"cp {QuoteBashLiteral(wslTempDebPath)} {QuoteBashLiteral(wslDebPath)}");
            if (installAfterBuild)
            {
                Log.Information($"Installing desktop DEB in WSL distro '{distro}' as root.");
                InvokeWslRootCommand(distro, $"dpkg -i {QuoteBashLiteral(wslTempDebPath)}");
            }

            InvokeWslCommand(distro, $"rm -rf {QuoteBashLiteral(wslBuildRoot)}");
        }
        else
        {
            InvokeProcess("chmod", new List<string> { "+x", Path.Combine(applicationDirectory, executableName), Path.Combine(debStagingDirectory, "DEBIAN", "postinst"), Path.Combine(debStagingDirectory, "DEBIAN", "postrm") }, RepoRootPath, true);
            InvokeProcess("dpkg-deb", new List<string> { "--build", "--root-owner-group", debStagingDirectory, debFilePath }, RepoRootPath, true);
            if (installAfterBuild)
            {
                Log.Information("Launching interactive sudo for desktop DEB install. Enter your password if prompted.");
                InvokeInteractiveProcess("sudo", new List<string> { "dpkg", "-i", debFilePath }, RepoRootPath, true);
            }
        }

        return debFilePath;
    }

    private string ResolveDesktopDebRid()
    {
        var runtimeId =
            string.IsNullOrWhiteSpace(Rid) ||
            string.Equals(Rid, "win-x64", StringComparison.OrdinalIgnoreCase)
                ? "linux-x64"
                : Rid;

        if (!runtimeId.StartsWith("linux-", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Desktop DEB packaging requires a Linux RID, but '{runtimeId}' was provided.");
        }

        return runtimeId;
    }

    private DeploymentResult DeployDirectorCore(string? packageVersionOverride = null)
    {
        try
        {
            if (!CommandExists("dotnet"))
            {
                return CreateDeploymentResult("Director", "Skipped", "dotnet was not found in PATH.");
            }

            if (!CommandExists("nuget") && !CommandExists("dotnet"))
            {
                return CreateDeploymentResult("Director", "Skipped", "nuget or dotnet nuget was not found in PATH.");
            }

            var nupkgPath = ExecuteDirectorToolPipeline(
                "nupkg",
                installAfterPack: true,
                skipVersionBumpValue: SkipVersionBump || !string.IsNullOrWhiteSpace(packageVersionOverride),
                skipProcessStopValue: SkipProcessStop,
                packageVersionOverride: packageVersionOverride);

            return CreateDeploymentResult("Director", WhatIf ? "WhatIf" : "Success", WhatIf ? $"Would install Director from {nupkgPath}." : $"Installed Director from {nupkgPath}.");
        }
        catch (Exception ex)
        {
            return CreateDeploymentResult("Director", "Failed", ex.Message);
        }
    }

    private DeploymentResult DeployWebUiCore(string? packageVersionOverride = null)
    {
        try
        {
            if (!CommandExists("dotnet"))
            {
                return CreateDeploymentResult("WebUi", "Skipped", "dotnet was not found in PATH.");
            }

            if (!CommandExists("nuget") && !CommandExists("dotnet"))
            {
                return CreateDeploymentResult("WebUi", "Skipped", "nuget or dotnet nuget was not found in PATH.");
            }

            var nupkgPath = ExecuteWebUiToolPipeline(
                "nupkg",
                installAfterPack: true,
                skipVersionBumpValue: SkipVersionBump || !string.IsNullOrWhiteSpace(packageVersionOverride),
                packageVersionOverride: packageVersionOverride);

            return CreateDeploymentResult("WebUi", WhatIf ? "WhatIf" : "Success", WhatIf ? $"Would install WebUi from {nupkgPath}." : $"Installed WebUi from {nupkgPath}.");
        }
        catch (Exception ex)
        {
            return CreateDeploymentResult("WebUi", "Failed", ex.Message);
        }
    }

    private DeploymentResult DeployAndroidSelection(string targetName, bool expectEmulator, string requestedSerial)
    {
        try
        {
            if (!CommandExists("adb") && ResolveAdbPath() == "adb")
            {
                return CreateDeploymentResult(targetName, "Skipped", "adb was not found in PATH or Android SDK.");
            }

            var resolution = ResolveAndroidDevice(expectEmulator, requestedSerial);
            if (!string.Equals(resolution.Status, "Success", StringComparison.OrdinalIgnoreCase))
            {
                return CreateDeploymentResult(targetName, resolution.Status, resolution.Message);
            }

            DeployAndroidCore(resolution.Serial);
            return CreateDeploymentResult(targetName, WhatIf ? "WhatIf" : "Success", WhatIf ? $"Would deploy to {resolution.Serial}." : $"Deployed to {resolution.Serial}.");
        }
        catch (Exception ex)
        {
            return CreateDeploymentResult(targetName, "Failed", ex.Message);
        }
    }

    private DeploymentResult DeployDesktopMsixCore()
    {
        try
        {
            if (!OperatingSystem.IsWindows())
            {
                return CreateDeploymentResult("DesktopMsix", "Skipped", "MSIX deployment is only available on Windows.");
            }

            var packagePath = BuildDesktopMsixCore(installAfterBuild: true);
            return CreateDeploymentResult("DesktopMsix", WhatIf ? "WhatIf" : "Success", WhatIf ? $"Would build/install {packagePath}." : $"Built and installed {packagePath}.");
        }
        catch (Exception ex)
        {
            return CreateDeploymentResult("DesktopMsix", "Failed", ex.Message);
        }
    }

    private DeploymentResult DeployDesktopDebCore()
    {
        try
        {
            if (OperatingSystem.IsWindows() && GetWslDistrosCore().Count == 0)
            {
                return CreateDeploymentResult("DesktopDeb", "Skipped", "WSL is not available.");
            }

            var debPath = BuildDesktopDebCore(installAfterBuild: true);
            return CreateDeploymentResult("DesktopDeb", WhatIf ? "WhatIf" : "Success", WhatIf ? $"Would build/install {debPath}." : $"Built and installed {debPath}.");
        }
        catch (Exception ex)
        {
            return CreateDeploymentResult("DesktopDeb", "Failed", ex.Message);
        }
    }

    private void WriteVersionInfo()
    {
        var version = ResolveVersionDetails(PackageVersion);
        WriteJsonToConsole(new
        {
            semver = version.SemVer,
            major = version.Major,
            minor = version.Minor,
            patch = version.Patch,
            commits = version.CommitsSinceVersionSource,
            versionCode = version.VersionCode
        });
    }

    private string RunBumpGitVersionPatch()
    {
        var gitVersionPath = Path.Combine(RepoRootPath, "GitVersion.yml");
        if (!File.Exists(gitVersionPath))
        {
            throw new FileNotFoundException($"GitVersion.yml not found at {gitVersionPath}");
        }

        var content = File.ReadAllText(gitVersionPath);
        var match = Regex.Match(content, @"(?m)^next-version:\s*(\d+)\.(\d+)\.(\d+)");
        if (!match.Success)
        {
            throw new InvalidOperationException("Could not parse next-version from GitVersion.yml.");
        }

        var major = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var minor = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        var patch = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture) + 1;
        var nextVersion = $"{major}.{minor}.{patch}";

        if (!ShouldExecuteAction($"Update GitVersion.yml next-version to {nextVersion}"))
        {
            return nextVersion;
        }

        var updated = Regex.Replace(
            content,
            @"(?m)^(next-version:\s*)\d+\.\d+\.\d+",
            match => $"{match.Groups[1].Value}{nextVersion}");
        File.WriteAllText(gitVersionPath, updated);
        InvokeGit(new List<string> { "add", "GitVersion.yml" }, false);
        return nextVersion;
    }

    private void RunUpdateDotnetToolTarget()
    {
        var resolvedProjectPath = ResolveProjectPathOrDefault(ProjectPath, Path.Combine("src", "McpServerManager.Director", "McpServerManager.Director.csproj"));
        var resolvedToolId = string.IsNullOrWhiteSpace(ToolId) ? "SharpNinja.McpServer.Director" : ToolId;
        var resolvedToolCommand = string.IsNullOrWhiteSpace(ToolCommand) ? "director" : ToolCommand;
        var directorProjectPath = Path.Combine(RepoRootPath, "src", "McpServerManager.Director", "McpServerManager.Director.csproj");
        var isDirectorTool = string.Equals(Path.GetFullPath(resolvedProjectPath), Path.GetFullPath(directorProjectPath), StringComparison.OrdinalIgnoreCase)
            && string.Equals(resolvedToolId, "SharpNinja.McpServer.Director", StringComparison.OrdinalIgnoreCase)
            && string.Equals(resolvedToolCommand, "director", StringComparison.OrdinalIgnoreCase);
        var packagePath = isDirectorTool
            ? ExecuteDirectorToolPipeline(
                NupkgDir,
                installAfterPack: true,
                skipVersionBumpValue: SkipVersionBump,
                skipProcessStopValue: SkipProcessStop)
            : ExecuteDotnetToolPipeline(
                resolvedProjectPath,
                resolvedToolId,
                resolvedToolCommand,
                NupkgDir,
                installAfterPack: true,
                skipVersionBumpValue: SkipVersionBump,
                skipProcessStopValue: SkipProcessStop);
        Log.Information($"Dotnet tool pipeline complete: {packagePath}");
    }

    private void RunPublishToolsTarget()
    {
        var version = ResolveVersionDetails(PackageVersion).SemVer;
        if (!ShouldExecuteAction($"Pack and publish Director and mcp-web {version} to {NuGetSource}"))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(NuGetSource))
        {
            throw new InvalidOperationException("NuGetSource must be set to publish tools.");
        }

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("NUGET_API_KEY")))
        {
            throw new InvalidOperationException("NUGET_API_KEY must be set to publish tools.");
        }

        var sdkVersionText = InvokeDotNet(new List<string> { "--version" }, RepoRootPath)
            .StandardOutputLines.FirstOrDefault()?.Trim();
        var normalizedSdkVersion = sdkVersionText?.Split('-')[0];
        if (!Version.TryParse(normalizedSdkVersion, out var sdkVersion)
            || sdkVersion < new Version(10, 0, 300))
        {
            throw new InvalidOperationException(
                $"PublishTools requires .NET SDK 10.0.300 or newer for NUGET_API_KEY support (found '{sdkVersionText ?? "<none>"}').");
        }

        var directorPackage = ExecuteDirectorToolPipeline(
            ArtifactsDirectoryPath,
            installAfterPack: false,
            skipVersionBumpValue: true,
            skipProcessStopValue: true,
            packageVersionOverride: version);
        var webPackage = ExecuteWebUiToolPipeline(
            ArtifactsDirectoryPath,
            installAfterPack: false,
            skipVersionBumpValue: true,
            packageVersionOverride: version);

        foreach (var packagePath in new[] { directorPackage, webPackage })
        {
            if (!File.Exists(packagePath))
            {
                throw new FileNotFoundException($"Tool package was not created: {packagePath}", packagePath);
            }
        }

        foreach (var packagePath in new[] { directorPackage, webPackage })
        {
            InvokeDotNet(
                new List<string> { "nuget", "push", packagePath, "--source", NuGetSource, "--skip-duplicate", "--no-symbols", "--timeout", "900" },
                RepoRootPath);
            Log.Information($"Push completed for {Path.GetFileName(packagePath)} to {NuGetSource} (published or already present).");
        }
    }

    private void RunPackDirectorToolTarget()
    {
        var packagePath = ExecuteDirectorToolPipeline(
            ArtifactsDirectoryPath,
            installAfterPack: false,
            skipVersionBumpValue: true,
            skipProcessStopValue: true);
        Log.Information($"Director package ready: {packagePath}");
    }

    private void RunUpdateDirectorToolTarget()
    {
        var result = DeployDirectorCore();
        if (string.Equals(result.Status, "Failed", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(result.Message);
        }

        Log.Information(result.Message);
    }

    private void RunPublishWebZipTarget()
    {
        var version = ResolveVersionDetails(PackageVersion);
        var projectPath = Path.Combine(RepoRootPath, "src", "McpServerManager.Web", "McpServerManager.Web.csproj");
        var publishDirectory = Path.Combine(ArtifactsDirectoryPath, "web");
        var zipPath = Path.Combine(ArtifactsDirectoryPath, $"McpServerManager.Web-{version.SemVer}.zip");

        if (!ShouldExecuteAction($"Publish McpServerManager.Web {version.SemVer}"))
        {
            Log.Information($"Would publish McpServerManager.Web to {zipPath}");
            return;
        }

        EnsureDirectoryExists(ArtifactsDirectoryPath);
        ClearDirectory(publishDirectory);
        InvokeDotNet(
            new List<string>
            {
                "publish",
                projectPath,
                "/p:AssemblyVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                "/p:FileVersion=" + $"{version.Major}.{version.Minor}.{version.Patch}",
                "/p:InformationalVersion=" + version.SemVer,
                "-c",
                Configuration,
                "-p:Version=" + version.SemVer,
                "-o",
                publishDirectory
            },
            RepoRootPath);

        if (File.Exists(zipPath))
        {
            File.Delete(zipPath);
        }

        ZipFile.CreateFromDirectory(publishDirectory, zipPath, CompressionLevel.Optimal, false);
        Log.Information($"Web publish ready: {zipPath}");
    }

    private void RunUpdateWebUiToolTarget()
    {
        var result = DeployWebUiCore();
        if (string.Equals(result.Status, "Failed", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(result.Message);
        }

        Log.Information(result.Message);
    }

    private void RunBuildAndroidPackageTarget()
    {
        var apkPath = BuildAndroidPackageCore();
        Log.Information($"Android package ready: {apkPath}");
    }

    private void RunDeployAndroidTarget()
    {
        var targetSerial = !string.IsNullOrWhiteSpace(DeviceSerial)
            ? DeviceSerial
            : !string.IsNullOrWhiteSpace(AndroidPhoneSerial)
                ? AndroidPhoneSerial
                : "ZD222QH58Q";
        DeployAndroidCore(targetSerial);
        Log.Information($"Android deployment completed for {targetSerial}");
    }

    private void RunBuildDesktopMsixTarget()
    {
        var msixPath = BuildDesktopMsixCore(installAfterBuild: Install);
        Log.Information($"Desktop MSIX ready: {msixPath}");
    }

    private void RunBuildDesktopDebTarget()
    {
        var debPath = BuildDesktopDebCore(installAfterBuild: Install);
        Log.Information($"Desktop DEB ready: {debPath}");
    }

    private void RunDeployAllTarget()
    {
        var selections = ParseDeploySelections();
        var requested = string.IsNullOrWhiteSpace(DeploySelection) ? "All" : DeploySelection;
        Log.Information($"DeployAll requested selections: {requested}");
        Log.Information($"DeployAll expanded selections ({selections.Count}): {string.Join(", ", selections)}");
        Log.Information($"DeployAll configuration: Configuration={Configuration}, WhatIf={WhatIf}, PackageVersion={(string.IsNullOrWhiteSpace(PackageVersion) ? "<auto>" : PackageVersion)}");
        var dotnetToolPackageVersionOverride = ResolveDeployAllDotnetToolPackageVersionOverride(selections);
        if (!string.IsNullOrWhiteSpace(dotnetToolPackageVersionOverride))
        {
            Log.Information($"DeployAll dotnet tool package version: {dotnetToolPackageVersionOverride}");
        }

        var results = new List<DeploymentResult>();
        for (var i = 0; i < selections.Count; i++)
        {
            results.Add(RunDeploySelection(selections[i], i + 1, selections.Count, dotnetToolPackageVersionOverride));
        }

        ShowDeploySummary(results);
        if (results.Any(x => x.Status == "Failed"))
        {
            throw new InvalidOperationException("One or more deploy targets failed.");
        }
    }
}
