# Operations Documentation

The Keycloak guides describe an optional OIDC deployment for McpServerManager. Start with an existing Keycloak instance and administrator access. The repository provides scripts to configure the realm and clients.

- [Client architecture](./ClientArchitecture.md) describes the API, Director, and Web clients and their authentication flows.
- [Setup scripts](./SetupScripts.md) covers realm provisioning, role assignment, and client configuration.

For the ASP.NET Core Web host, configure `Authentication:Schemes:OpenIdConnect` with the authority and client ID. Supply the client secret through the host's local configuration or the `Authentication__Schemes__OpenIdConnect__ClientSecret` environment variable. Keep credentials out of source control. The host can discover the authority from the configured QBrain server when `DiscoverAuthorityFromMcpAuthConfig` is enabled.
