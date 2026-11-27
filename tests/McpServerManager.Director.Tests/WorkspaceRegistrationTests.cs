using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Xunit.Sdk;

namespace McpServerManager.Director.Tests;

/// <summary>Verifies Director's workspace registration contract through a scripted loopback QBrain server.</summary>
/// <remarks>
/// 2026-11-26, FR-DIRECTOR-002, TR-DIRECTOR-AUTH-001, TEST-DIRECTOR-002.
/// Covers AC-DIRECTOR-REGISTRATION-BOOTSTRAP, AC-DIRECTOR-REGISTRATION-REQUEST,
/// AC-DIRECTOR-REGISTRATION-COMPATIBILITY, and AC-DIRECTOR-REGISTRATION-FAILURES.
/// The mock and production bindings use identical cases, observations, and assertions.
/// </remarks>
public sealed class WorkspaceRegistrationTests
{
    private const string DefaultKey = "fixture-default-key";
    private const string MarkerKey = "fixture-workspace-key";
    private const string WorkspaceName = "fixture";
    private const string RegistrationRoute = "/mcpserver/workspace";

    private static bool UseMockBinding =>
        Environment.GetEnvironmentVariable("DIRECTOR_REGISTRATION_MOCK_GATE") == "1";

    /// <summary>Checks the same registration cases and emitted HTTP requests in both bindings.</summary>
    [Theory]
    [InlineData("none", 200, 201)]
    [InlineData("same-server", 200, 201)]
    [InlineData("other-server", 200, 201)]
    [InlineData("none", 404, 201)]
    [InlineData("none", 503, 201)]
    [InlineData("none", 200, 401)]
    [InlineData("none", 200, 403)]
    public async Task AddWorkspace_FollowsRegistrationContract(string marker, int keyStatus, int registerStatus)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cancellation.CancelAfter(TimeSpan.FromSeconds(30));
        var ct = cancellation.Token;
        var directory = Directory.CreateTempSubdirectory("director-workspace-registration-");
        try
        {
            var source = Directory.CreateDirectory(Path.Combine(directory.FullName, "source")).FullName;
            var target = Directory.CreateDirectory(Path.Combine(directory.FullName, "new workspace")).FullName;
            var origin = ReserveLoopbackOrigin();
            using var listener = CreateListener(origin);
            var useMarker = marker == "same-server";
            if (marker != "none")
            {
                await WriteMarkerAsync(source, useMarker ? origin : ReserveLoopbackOrigin(), ct).ConfigureAwait(true);
            }

            var requests = new List<Request>();
            var server = ServeAsync(listener, requests, origin, keyStatus, registerStatus, ct);
            CliResult result;
            try
            {
                result = UseMockBinding
                    ? await RunContractStubAsync(target, source, origin, useMarker, ct).ConfigureAwait(true)
                    : await DirectorRunner.RunAsync(
                        $"add-workspace --server {origin} --workspace \"{target}\" --name {WorkspaceName}", source)
                        .ConfigureAwait(true);
            }
            finally
            {
                await cancellation.CancelAsync().ConfigureAwait(true);
                await server.ConfigureAwait(true);
            }

            VerifyRegistration(source, target, useMarker, keyStatus, registerStatus,
                new RegistrationObservation(result, requests, File.Exists(MarkerPath(target))));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Runs the real Director parser with an explicit scripted transport origin in both gates.</summary>
    [Fact]
    public async Task AddWorkspace_HelpRequiresNoServer()
    {
        var directory = Directory.CreateTempSubdirectory("director-workspace-help-");
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cancellation.CancelAfter(TimeSpan.FromSeconds(20));
        try
        {
            var origin = ReserveLoopbackOrigin();
            using var listener = CreateListener(origin);
            var requests = new List<Request>();
            var server = ServeAsync(listener, requests, origin, 200, 201, cancellation.Token);
            CliResult result;
            try
            {
                result = await DirectorRunner.RunAsync($"add-workspace --server {origin} --help", directory.FullName)
                    .ConfigureAwait(true);
            }
            finally
            {
                await cancellation.CancelAsync().ConfigureAwait(true);
                await server.ConfigureAwait(true);
            }

            VerifyHelp(result, requests);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Checks the same two client acquisitions, observations, and request trace in each binding.</summary>
    [Fact]
    public async Task ControlPlane_RequestsAndReusesServerKeyOnDemand()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cancellation.CancelAfter(TimeSpan.FromSeconds(20));
        var ct = cancellation.Token;
        var origin = ReserveLoopbackOrigin();
        using var listener = CreateListener(origin);
        var requests = new List<Request>();
        var server = ServeAsync(listener, requests, origin, 200, 201, ct);

        using var fixtureClient = new HttpClient { BaseAddress = origin };
        using var context = UseMockBinding ? null : new DirectorMcpContext(new McpHttpClient(origin.AbsoluteUri, "", ""), null);
        var mockAcquisition = new Lazy<Task<ClientObservation>>(() => AcquireMockClientAsync(fixtureClient, ct));
        var requestsBeforeAcquisition = requests.Count;
        ClientObservation first;
        ClientObservation second;
        try
        {
            first = await GetClientAsync().ConfigureAwait(true);
            second = await GetClientAsync().ConfigureAwait(true);
        }
        finally
        {
            await cancellation.CancelAsync().ConfigureAwait(true);
            await server.ConfigureAwait(true);
        }

        VerifyControlClient(requestsBeforeAcquisition, first, second, requests);

        async Task<ClientObservation> GetClientAsync()
        {
            if (context is null)
                return await mockAcquisition.Value.ConfigureAwait(true);

            var client = await context.GetRequiredControlApiClientAsync(ct).ConfigureAwait(true);
            return new ClientObservation(client, client.ApiKey);
        }
    }

    /// <summary>Proves that the shared registration assertion rejects one deliberately corrupt observation at a time.</summary>
    [Theory]
    [InlineData("order")]
    [InlineData("count")]
    [InlineData("method")]
    [InlineData("lookup-header")]
    [InlineData("lookup-workspace-header")]
    [InlineData("registration-header")]
    [InlineData("workspace-header")]
    [InlineData("payload")]
    [InlineData("payload-name")]
    [InlineData("payload-enabled")]
    [InlineData("payload-extra-field")]
    [InlineData("output-redaction")]
    [InlineData("marker-credential-redaction")]
    [InlineData("exit-code")]
    [InlineData("missing-marker")]
    [InlineData("trust")]
    [InlineData("trust-header")]
    [InlineData("trust-workspace-header")]
    [InlineData("nonce")]
    public void RegistrationAssertions_RejectCorruptObservation(string corruption)
    {
        const string source = "fixture source";
        const string target = "fixture target";
        var lookup = new Request("GET", "/api-key", null, null, "", null);
        var registration = new Request("POST", RegistrationRoute, DefaultKey, null,
            """{"workspacePath":"fixture target","name":"fixture","isEnabled":true}""", null);
        var health = new Request("GET", "/health", MarkerKey, target, "", "fixture-nonce");
        var result = new CliResult(0, "Workspace trusted: fixture target", "");
        var correct = new RegistrationObservation(result, [lookup, registration, health], true);
        VerifyRegistration(source, target, false, 200, 201, correct);

        var corrupt = corruption switch
        {
            "order" => correct with { Requests = [registration, lookup, health] },
            "count" => correct with { Requests = [lookup, lookup, registration, health] },
            "method" => correct with { Requests = [lookup, registration with { Method = "PUT" }, health] },
            "lookup-header" => correct with { Requests = [lookup with { ApiKey = MarkerKey }, registration, health] },
            "lookup-workspace-header" => correct with { Requests = [lookup with { WorkspacePath = source }, registration, health] },
            "registration-header" => correct with { Requests = [lookup, registration with { ApiKey = MarkerKey }, health] },
            "workspace-header" => correct with { Requests = [lookup, registration with { WorkspacePath = source }, health] },
            "payload" => correct with { Requests = [lookup, registration with { Body = """{"workspacePath":"wrong path","name":"fixture","isEnabled":true}""" }, health] },
            "payload-name" => correct with { Requests = [lookup, registration with { Body = """{"workspacePath":"fixture target","name":"wrong name","isEnabled":true}""" }, health] },
            "payload-enabled" => correct with { Requests = [lookup, registration with { Body = """{"workspacePath":"fixture target","name":"fixture","isEnabled":false}""" }, health] },
            "payload-extra-field" => correct with { Requests = [lookup, registration with { Body = """{"workspacePath":"fixture target","name":"fixture","isEnabled":true,"isPrimary":true}""" }, health] },
            "output-redaction" => correct with { Result = result with { StdErr = DefaultKey } },
            "marker-credential-redaction" => correct with { Result = result with { StdErr = MarkerKey[..8] } },
            "exit-code" => correct with { Result = result with { ExitCode = 1 } },
            "missing-marker" => correct with { MarkerExists = false },
            "trust" => correct with { Result = result with { StdOut = "Registration completed" } },
            "trust-header" => correct with { Requests = [lookup, registration, health with { ApiKey = DefaultKey }] },
            "trust-workspace-header" => correct with { Requests = [lookup, registration, health with { WorkspacePath = source }] },
            "nonce" => correct with { Requests = [lookup, registration, health with { Nonce = null }] },
            _ => throw new ArgumentOutOfRangeException(nameof(corruption)),
        };

        Assert.ThrowsAny<XunitException>(() => VerifyRegistration(source, target, false, 200, 201, corrupt));
    }

    /// <summary>Proves that failure assertions reject a diagnostic with the wrong HTTP status.</summary>
    [Theory]
    [InlineData(404, 201, "503")]
    [InlineData(503, 201, "404")]
    [InlineData(200, 401, "403")]
    [InlineData(200, 403, "401")]
    public void RegistrationAssertions_RejectWrongFailureStatus(int keyStatus, int registerStatus, string wrongStatus)
    {
        const string source = "fixture source";
        const string target = "fixture target";
        var lookup = new Request("GET", "/api-key", null, null, "", null);
        var registration = new Request("POST", RegistrationRoute, DefaultKey, null,
            """{"workspacePath":"fixture target","name":"fixture","isEnabled":true}""", null);
        Request[] requests = keyStatus == 200 ? [lookup, registration] : [lookup];
        var status = (keyStatus == 200 ? registerStatus : keyStatus).ToString(CultureInfo.InvariantCulture);
        var correct = new RegistrationObservation(new CliResult(1, "", status), requests, false);
        VerifyRegistration(source, target, false, keyStatus, registerStatus, correct);

        var corrupt = correct with { Result = correct.Result with { StdErr = wrongStatus } };
        Assert.ThrowsAny<XunitException>(() => VerifyRegistration(source, target, false, keyStatus, registerStatus, corrupt));
    }

    /// <summary>Proves that help assertions reject both network activity and the wrong help output.</summary>
    [Fact]
    public void HelpAssertions_RejectNetworkActivityOrWrongOutput()
    {
        var result = new CliResult(0, "--server", "");
        VerifyHelp(result, []);
        Assert.ThrowsAny<XunitException>(() => VerifyHelp(result, [new Request("GET", "/api-key", null, null, "", null)]));
        Assert.ThrowsAny<XunitException>(() => VerifyHelp(result with { StdOut = "" }, []));
    }

    /// <summary>Proves that client assertions reject eager lookup, replacement clients and inconsistent keys.</summary>
    [Fact]
    public void ControlAssertions_RejectEagerLookupAndIncorrectReuse()
    {
        var client = new ClientObservation(new object(), DefaultKey);
        var lookup = new Request("GET", "/api-key", null, null, "", null);
        VerifyControlClient(0, client, client, [lookup]);
        Assert.ThrowsAny<XunitException>(() => VerifyControlClient(1, client, client, [lookup]));
        Assert.ThrowsAny<XunitException>(() => VerifyControlClient(0, client, client with { Instance = new object() }, [lookup]));
        Assert.ThrowsAny<XunitException>(() => VerifyControlClient(0, client, client with { Key = "wrong key" }, [lookup]));
        Assert.ThrowsAny<XunitException>(() => VerifyControlClient(0, client, client, [lookup, lookup]));
    }

    private static void VerifyRegistration(string source, string target, bool useMarker, int keyStatus, int registerStatus,
        RegistrationObservation observation)
    {
        var success = keyStatus == 200 && registerStatus == 201;
        Assert.Equal(success ? 0 : 1, observation.Result.ExitCode);
        Assert.DoesNotContain(DefaultKey, observation.Result.AllOutput, StringComparison.Ordinal);
        Assert.DoesNotContain(MarkerKey[..8], observation.Result.AllOutput, StringComparison.Ordinal);
        Assert.Equal(success, observation.MarkerExists);

        var paths = new List<string>();
        if (!useMarker)
            paths.Add("/api-key");
        if (keyStatus == 200)
            paths.Add(RegistrationRoute);
        if (success)
            paths.Add("/health");
        Assert.Equal(paths, observation.Requests.Select(request => request.Path));
        if (!useMarker)
            VerifyLookup(observation.Requests[0]);

        if (keyStatus != 200)
        {
            Assert.Contains(keyStatus.ToString(CultureInfo.InvariantCulture), observation.Result.AllOutput, StringComparison.Ordinal);
            return;
        }

        var registration = observation.Requests[useMarker ? 0 : 1];
        Assert.Equal("POST", registration.Method);
        Assert.Equal(useMarker ? MarkerKey : DefaultKey, registration.ApiKey);
        Assert.Equal(useMarker ? source : null, registration.WorkspacePath);
        using var body = JsonDocument.Parse(registration.Body);
        var payload = body.RootElement;
        Assert.Equal(new[] { "isEnabled", "name", "workspacePath" },
            payload.EnumerateObject().Select(field => field.Name).Order(StringComparer.Ordinal));
        Assert.Equal(target, payload.GetProperty("workspacePath").GetString());
        Assert.Equal(WorkspaceName, payload.GetProperty("name").GetString());
        Assert.True(payload.GetProperty("isEnabled").GetBoolean());

        if (!success)
        {
            Assert.Contains(registerStatus.ToString(CultureInfo.InvariantCulture), observation.Result.AllOutput, StringComparison.Ordinal);
            return;
        }

        var health = observation.Requests[^1];
        Assert.Equal("GET", health.Method);
        Assert.Equal(MarkerKey, health.ApiKey);
        Assert.Equal(target, health.WorkspacePath);
        Assert.False(string.IsNullOrWhiteSpace(health.Nonce));
        Assert.Contains("Workspace trusted:", observation.Result.AllOutput, StringComparison.Ordinal);
    }

    private static void VerifyHelp(CliResult result, IReadOnlyList<Request> requests)
    {
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("--server", result.AllOutput, StringComparison.Ordinal);
        Assert.Empty(requests);
    }

    private static void VerifyControlClient(int requestsBeforeAcquisition, ClientObservation first, ClientObservation second,
        IReadOnlyList<Request> requests)
    {
        Assert.Equal(0, requestsBeforeAcquisition);
        Assert.Same(first.Instance, second.Instance);
        Assert.Equal(DefaultKey, first.Key);
        Assert.Equal(DefaultKey, second.Key);
        VerifyLookup(Assert.Single(requests));
    }

    private static void VerifyLookup(Request request)
    {
        Assert.Equal("GET", request.Method);
        Assert.Equal("/api-key", request.Path);
        Assert.Null(request.ApiKey);
        Assert.Null(request.WorkspacePath);
    }

    private static async Task<ClientObservation> AcquireMockClientAsync(HttpClient client, CancellationToken ct)
    {
        var payload = await client.GetFromJsonAsync<JsonElement>(new Uri("/api-key", UriKind.Relative), ct)
            .ConfigureAwait(true);
        return new ClientObservation(new object(), payload.GetProperty("apiKey").GetString());
    }

    private static async Task<CliResult> RunContractStubAsync(string target, string source, Uri origin, bool useMarker, CancellationToken ct)
    {
        using var client = new HttpClient { BaseAddress = origin };
        if (useMarker)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", MarkerKey);
            client.DefaultRequestHeaders.Add("X-Workspace-Path", source);
        }
        else
        {
            using var lookup = await client.GetAsync(new Uri("/api-key", UriKind.Relative), ct).ConfigureAwait(true);
            if (!lookup.IsSuccessStatusCode)
                return new CliResult(1, "", ((int)lookup.StatusCode).ToString(CultureInfo.InvariantCulture));

            var payload = await lookup.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct).ConfigureAwait(true);
            client.DefaultRequestHeaders.Add("X-Api-Key", payload.GetProperty("apiKey").GetString());
        }

        using var registration = await client.PostAsJsonAsync(new Uri(RegistrationRoute, UriKind.Relative),
            new { workspacePath = target, name = WorkspaceName, isEnabled = true }, ct).ConfigureAwait(true);
        if (!registration.IsSuccessStatusCode)
            return new CliResult(1, "", ((int)registration.StatusCode).ToString(CultureInfo.InvariantCulture));

        var marker = await File.ReadAllTextAsync(MarkerPath(target), ct).ConfigureAwait(true);
        if (!string.Equals(marker, RenderMarker(target, origin), StringComparison.Ordinal))
            return new CliResult(1, "", "Generated marker failed validation");

        using var markerClient = new HttpClient { BaseAddress = origin };
        markerClient.DefaultRequestHeaders.Add("X-Api-Key", MarkerKey);
        markerClient.DefaultRequestHeaders.Add("X-Workspace-Path", target);
        var nonce = Guid.NewGuid().ToString("N");
        var health = await markerClient.GetFromJsonAsync<JsonElement>(new Uri($"/health?nonce={nonce}", UriKind.Relative), ct)
            .ConfigureAwait(true);
        return string.Equals(nonce, health.GetProperty("nonce").GetString(), StringComparison.Ordinal)
            ? new CliResult(0, "Workspace trusted: " + target, "")
            : new CliResult(1, "", "Health nonce did not match");
    }

    private static async Task ServeAsync(HttpListener listener, List<Request> requests, Uri origin,
        int keyStatus, int registerStatus, CancellationToken ct)
    {
        try
        {
            while (true)
            {
                var context = await listener.GetContextAsync().WaitAsync(ct).ConfigureAwait(false);
                using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
                var path = context.Request.Url!.AbsolutePath;
                var body = await reader.ReadToEndAsync(ct).ConfigureAwait(false);
                var nonce = context.Request.QueryString["nonce"];
                requests.Add(new Request(context.Request.HttpMethod, path, context.Request.Headers["X-Api-Key"],
                    context.Request.Headers["X-Workspace-Path"], body, nonce));

                object response;
                switch (path)
                {
                    case "/api-key":
                        context.Response.StatusCode = keyStatus;
                        response = new { apiKey = DefaultKey, workspacePath = "unrelated fixture workspace" };
                        break;
                    case RegistrationRoute:
                        context.Response.StatusCode = registerStatus;
                        if (registerStatus == 201)
                        {
                            using var registration = JsonDocument.Parse(body);
                            await WriteMarkerAsync(registration.RootElement.GetProperty("workspacePath").GetString()!, origin, ct)
                                .ConfigureAwait(false);
                        }
                        response = new { success = registerStatus == 201, detail = DefaultKey };
                        break;
                    case "/health":
                        response = new { nonce };
                        break;
                    default:
                        context.Response.StatusCode = 404;
                        response = new { error = "Unexpected path" };
                        break;
                }

                var bytes = JsonSerializer.SerializeToUtf8Bytes(response);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = bytes.Length;
                await context.Response.OutputStream.WriteAsync(bytes, ct).ConfigureAwait(false);
                context.Response.Close();
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
    }

    private static string MarkerPath(string path) => Path.Combine(path, "AGENTS-README-FIRST.yaml");

    private static Task WriteMarkerAsync(string path, Uri origin, CancellationToken ct) =>
        File.WriteAllTextAsync(MarkerPath(path), RenderMarker(path, origin), ct);

    private static string RenderMarker(string path, Uri origin)
    {
        const string canonicalFields =
            "pid=\nstartedAt=\nmarkerWrittenAtUtc=\nserverStartedAtUtc=\n" +
            "endpoints.health=\nendpoints.swagger=\nendpoints.swaggerUi=\nendpoints.mcpTransport=\n" +
            "endpoints.sessionLog=\nendpoints.sessionLogDialog=\nendpoints.contextSearch=\nendpoints.contextPack=\n" +
            "endpoints.contextSources=\nendpoints.todo=\nendpoints.repo=\nendpoints.desktop=\nendpoints.gitHub=\n" +
            "endpoints.tools=\nendpoints.workspace=\nendpoints.serverStartupUtc=\nendpoints.markerFileTimestamp=\n";
        var payload = $"canonicalization=\nport=\nbaseUrl={origin}\napiKey={MarkerKey}\nworkspace=\nworkspacePath={path}\n" + canonicalFields;
        var signature = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(MarkerKey), Encoding.UTF8.GetBytes(payload)));
        return $"baseUrl: {origin}\napiKey: {MarkerKey}\nworkspacePath: {path}\nsignature:\n  value: {signature}\n";
    }

    private static HttpListener CreateListener(Uri origin)
    {
        var listener = new HttpListener();
        listener.Prefixes.Add(origin.AbsoluteUri);
        listener.Start();
        return listener;
    }

    private static Uri ReserveLoopbackOrigin()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        return new Uri($"http://127.0.0.1:{port}/", UriKind.Absolute);
    }

    private sealed record Request(string Method, string Path, string? ApiKey, string? WorkspacePath, string Body, string? Nonce);
    private sealed record ClientObservation(object Instance, string? Key);
    private sealed record RegistrationObservation(CliResult Result, IReadOnlyList<Request> Requests, bool MarkerExists);
}
