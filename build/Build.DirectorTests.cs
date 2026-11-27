using Nuke.Common;

partial class Build
{
    [Parameter("Optional xUnit filter for the Director test project")]
    readonly string DirectorTestFilter = string.Empty;

    [Parameter("Receipt directory name under TestResults for the Director run")]
    readonly string DirectorTestRunId = string.Empty;

    /// <summary>Runs Director tests and retains their TRX in a run-specific directory.</summary>
    /// <remarks>2026-11-26, TEST-DIRECTOR-002. Captures mock, production-bound, and full Director verification.</remarks>
    Target TestDirector => _ => _
        .Description("Runs the Director test project, optionally with a test filter.")
        .Executes(() => TestManagerProject("McpServerManager.Director.Tests", DirectorTestFilter));

    /// <summary>Retains the full manager unit-project evidence for Director exit validation.</summary>
    /// <remarks>2026-11-26, TEST-DIRECTOR-002. Runs the five manager unit-test projects.</remarks>
    Target TestManagerUnits => _ => _
        .Description("Runs the five manager unit test projects and retains their TRX files.")
        .Executes(() =>
        {
            foreach (var project in new[]
                {
                    "McpServerManager.Core.Tests",
                    "McpServerManager.Desktop.Tests",
                    "McpServerManager.Director.Tests",
                    "McpServerManager.UI.Core.Tests",
                    "McpServerManager.Web.Tests",
                })
                TestManagerProject(project, string.Empty);
        });

    private void TestManagerProject(string projectName, string filter)
    {
        if (string.IsNullOrWhiteSpace(DirectorTestRunId)
            || DirectorTestRunId.Any(character => !char.IsAsciiLetterOrDigit(character) && character is not '-' and not '_'))
            throw new InvalidOperationException("Pass --director-test-run-id using letters, digits, dashes, or underscores.");

        var project = Path.Combine(RepoRootPath, "tests", projectName, projectName + ".csproj");
        var results = Path.Combine(RepoRootPath, "TestResults", DirectorTestRunId);
        var arguments = new List<string>
        {
            "test", project, "--configuration", Configuration, "--results-directory", results,
            "--logger", $"trx;LogFileName={projectName}.trx",
        };
        if (!string.IsNullOrWhiteSpace(filter))
            arguments.AddRange(["--filter", filter]);

        InvokeDotNet(arguments, RepoRootPath);
    }
}
