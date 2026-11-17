workspace "McpServerManager Web and Requirements Management" "Current and proposed C4 architecture for mcp-web, its cross-platform hosts, shared UI.Core boundaries, and the planned Requirements Management subsystem." {
    model {
        operator = person "McpServerManager Operator" "Uses the management UI for workspace, TODO, memory, session, template, search, health, and requirements workflows." "Current"
        requirementsAuthor = person "Requirements Author" "Creates and maintains FR, TR, TEST, acceptance criteria, documents, use cases, and diagrams." "Proposed"
        requirementsAnalyst = person "Requirements Analyst" "Inspects quality and traceability and repairs supported coverage gaps." "Proposed"
        requirementsAdministrator = person "Requirements Administrator" "Manages requirement layers and effective requirement scope." "Proposed"
        recoveryOperator = person "Recovery Operator" "Performs exceptional, reviewed, idempotent requirement recovery." "Proposed"
        requirementsReviewer = person "Requirements Reviewer" "Reviews authoritative audit history and operational health." "Proposed"

        mcpManager = softwareSystem "McpServerManager Management Clients" "Cross-platform management clients distributed as .NET tools and sharing UI.Core CQRS, ViewModels, and host adapter boundaries." "Current" {
            webToolLauncher = container "mcp-web Generic Launcher" "Portable .NET tool entry point that detects Windows x64 or Linux x64, selects the packaged executable, forwards arguments without shell parsing, and returns the child exit code." ".NET 10 console application, McpServerManager.Web.Tool" "Current,Executable" {
                properties {
                    "Source" "src/McpServerManager.Web.Tool"
                    "Package command" "mcp-web"
                    "Windows payload" "runtimes/win-x64/McpServerManager.Web.Hybrid.exe"
                    "Linux payload" "runtimes/linux-x64/McpServerManager.Web"
                    "Requirements" "FR-WEB-003, TEST-WEB-003"
                }
            }

            linuxWebHost = container "Linux Web Host" "ASP.NET Core process that configures Razor Components, cookie/OIDC authentication, authorization, static assets, Web services, and the interactive server runtime." ".NET 10 ASP.NET Core, McpServerManager.Web" "Current,Executable" {
                webBootstrap = component "ASP.NET Core Bootstrap" "Builds the host, selects URLs, configures YAML/environment settings, authentication, authorization, middleware, and Razor endpoints." "Program.cs" "Current"
                serverRenderer = component "Interactive Server Renderer" "Runs shared Razor components and circuits for browser clients." "Blazor interactive server" "Current"
                webBootstrap -> serverRenderer "Hosts"
            }

            windowsHybridHost = container "Windows Blazor Hybrid Host" "Windows x64 MAUI process that embeds the shared Web runtime in a local BlazorWebView and reuses the Web service graph and routes." ".NET MAUI Blazor Hybrid, McpServerManager.Web.Hybrid" "Current,Executable" {
                mauiBootstrap = component "MAUI Bootstrap" "Configures the native Windows application, Hybrid authentication state, BlazorWebView, app settings, and shared AddWebServices composition." "MauiProgram.cs" "Current"
                hybridWebView = component "BlazorWebView Shell" "Renders the shared Web routes and components locally after workspace auto-selection." "MAUI BlazorWebView" "Current"
                mauiBootstrap -> hybridWebView "Hosts"
            }

            webRuntime = container "Shared Web Runtime" "Shared Web assembly containing the Primer-style shell, Razor pages, authorization bridges, WebMcpContext, host adapters, and Web-specific services. It runs inside both Linux Web and Windows Hybrid processes." "Razor components and .NET services, McpServerManager.Web" "Current,SharedLibrary" {
                webShell = component "Shared Application Shell" "Routes, main navigation, workspace picker, connection status, agent chat, authorization routing, and workspace remount behavior." "Razor components" "Current" {
                    properties {
                        "Source" "Routes.razor; Components/Layout/MainLayout.razor; Components/Layout/NavMenu.razor"
                        "Workspace invalidation" "WorkspaceContextViewModel.ChangeVersion remounts the page body"
                    }
                }

                currentPages = component "Current Feature Pages" "Dashboard, workspaces, TODOs, memory, sessions, templates, context search, health, authentication, agents, and triage." "Razor components" "Current"
                webIdentity = component "Web Identity and Role Bridge" "Projects cookie/OIDC identity, access token, roles, and policy decisions into host services." "BearerTokenAccessor, WebHostIdentityProvider, WebRoleContext" "Current"
                webMcpContext = component "WebMcpContext" "Owns control-plane and active-workspace typed clients, synchronizes active workspace, forwards bearer or API-key identity, and performs one stale-key refresh retry." "SharpNinja.McpServer.Client" "Current"
                currentWebAdapters = component "Current Web API Adapters" "Implements existing UI.Core API ports for workspace, TODO, memory, session, health, voice, context, repository, configuration, agents, templates, and triage." "Host adapters" "Current"
                webComposition = component "Web Composition Root" "Registers scoped shared host services, Web adapters, UI dispatch, runtime services, CQRS handlers, and Web-specific services." "WebServiceRegistration.AddWebServices" "Current"

                requirementsShell = component "Requirements Shell and Navigation" "Adds the Requirements primary navigation entry, workspace-scoped secondary navigation, overview, route hierarchy, and shared operational-state presentation." "Planned Razor components" "Proposed" {
                    properties {
                        "Routes" "/requirements; /requirements/catalog; /requirements/traceability; /requirements/layers; /requirements/recovery; /requirements/documents; /requirements/use-cases; /requirements/audit"
                        "Requirements" "FR-WEB-004, FR-WEB-015"
                        "Approved assets" "00-subsystem-map.svg, 01-overview.svg, 11-system-states.svg"
                    }
                }

                requirementsPages = component "Requirements Feature Pages" "Thin Razor views for catalog/editor, traceability, layers/effective set, recovery, documents, use cases/diagrams, and audit. Pages bind reusable ViewModels and own only view concerns." "Planned Razor components" "Proposed" {
                    properties {
                        "Rule" "No service orchestration, persistence, or domain workflow in Razor pages"
                        "Requirements" "FR-WEB-005 through FR-WEB-015"
                        "Use cases" "10230 through 10236"
                    }
                }

                requirementsWebAdapters = component "Web Requirements Host Adapters" "Scoped host implementations of the target requirement service ports. They map typed-client results/errors, apply active-workspace routing, and preserve Web authentication boundaries." "Planned .NET adapters" "Proposed,InterfaceAdapter" {
                    properties {
                        "Definitions" "RequirementCatalogApiClientAdapter; RequirementTraceabilityApiClientAdapter; RequirementLayerApiClientAdapter; RequirementRecoveryApiClientAdapter; RequirementDocumentApiClientAdapter; UseCaseApiClientAdapter; RequirementAuditApiClientAdapter"
                        "Rule" "Adapters contain transport and host mapping only; handlers own workflows"
                    }
                }

                quadBrainIdentifierAdapter = component "QuadBrain Identifier Adapter" "Implements identifier generation through the workspace-authenticated OpenAI-compatible chat-completions endpoint and returns a candidate or typed failure." "Planned .NET adapter" "Proposed,InterfaceAdapter" {
                    properties {
                        "Definition" "QuadBrainRequirementIdentifierGenerator : IRequirementIdentifierGenerator"
                        "Endpoint" "POST /v1/chat/completions"
                        "Requirement" "FR-WEB-006"
                    }
                }

                webShell -> currentPages "Navigates to and hosts"
                webShell -> requirementsShell "Will host" "Razor navigation" "Proposed"
                requirementsShell -> requirementsPages "Will route to" "Razor routing" "Proposed"
                currentPages -> currentWebAdapters "Uses current ViewModels and adapters through CQRS"
                webComposition -> webIdentity "Registers"
                webComposition -> webMcpContext "Registers"
                webComposition -> currentWebAdapters "Registers"
                webComposition -> requirementsWebAdapters "Will register" "" "Proposed"
                webComposition -> quadBrainIdentifierAdapter "Will register" "" "Proposed"
                currentWebAdapters -> webMcpContext "Uses"
                requirementsWebAdapters -> webMcpContext "Will use" "" "Proposed"
                webIdentity -> webMcpContext "Supplies current bearer identity"
            }

            uiCore = container "Shared UI Application Core" "Platform-agnostic CQRS contracts, handlers, service ports, operation state, and reusable ViewModels consumed by Web, Hybrid, Director, and other hosts." ".NET 10 library and NuGet package, McpServerManager.UI.Core" "Current,SharedLibrary" {
                hostComposition = component "Shared Host Composition" "Registers CQRS dispatch, handlers, authorization fallbacks, infrastructure abstractions, host identity, and configured host API ports." "McpHostBuilderExtensions" "Current"
                dispatcher = component "CQRS Dispatcher" "Routes primitive/DTO commands and queries to behavior-owning handlers." "SharpNinja.McpServer.Cqrs" "Current,CQRS"
                workspaceContext = component "WorkspaceContextViewModel" "Owns active workspace path and increments ChangeVersion when workspace selection changes." "CommunityToolkit.Mvvm" "Current,ViewModel"

                currentRequirementsContracts = component "Current Requirements Contracts and Port" "Current minimal FR/TR/TEST/mapping DTOs, CRUD messages, document query, and IRequirementsApiClient. The shape omits most native QBrain fields." "RequirementsMessages.cs; IRequirementsApiClient.cs" "Current,CurrentLimited" {
                    properties {
                        "Current fields" "FR: id/title/body; TR: id/title/body; TEST: id/condition; mapping: frId/trIds"
                        "Known limitation" "No native acceptance criteria, status, priority, scope, testIds, use cases, diagrams, recovery, layers, ingest, audit, or typed failure contract"
                    }
                }
                currentRequirementsHandlers = component "Current Requirements Handlers" "Authorization-checked CRUD, mapping, assignment, and generation handlers for the current minimal port." "RequirementsHandlers.cs" "Current,CurrentLimited"
                currentRequirementsViewModels = component "Current Requirements ViewModels" "Basic FR/TR/TEST list/detail, mapping list, and document generation state used by Director." "UI.Core ViewModels" "Current,CurrentLimited"

                targetDomainContracts = component "Target Requirements Domain Contracts" "Complete host-agnostic projections of QBrain requirements, layers, recovery, documents, use cases, diagrams, coverage, audit, and typed operation results." "Planning definitions only" "Proposed" {
                    properties {
                        "Core definitions" "RequirementKind; RequirementKey; RequirementSummary; FunctionalRequirement; TechnicalRequirement; TestingRequirement; AcceptanceCriterion; RequirementMapping"
                        "Layer definitions" "RequirementLayer; RequirementScope; EffectiveRequirementSet; WorkspaceCurrentRequirementLayer"
                        "Recovery definitions" "RequirementRecoveryPayload; RequirementRecoveryPlan; RequirementRecoveryAction; RequirementRecoveryRun"
                        "Document definitions" "RequirementDocumentInput; RequirementIngestResult; GeneratedRequirementDocument"
                        "Use-case definitions" "UseCaseSummary; UseCaseAggregate; UseCaseActor; UseCaseFlow; UseCaseStep; UseCaseFrLink; UseCaseCoverage; UseCaseDiagramGraph; UseCaseDiagram"
                        "Audit definitions" "RequirementAuditEvent; RequirementAuditFilter; RequirementAuditPage"
                        "Failure definitions" "RequirementOperationError; ValidationIssue; ConflictDetail; PermissionDetail; StaleDataState"
                        "Requirements" "FR-WEB-004 through FR-WEB-015"
                    }
                }

                targetServicePorts = component "Target Requirements Service Ports" "Interface-segregated host boundaries implemented by Web and Director adapters. Ports contain transport-neutral DTOs and cancellation only." "Planning definitions only" "Proposed,Interface" {
                    properties {
                        "Interfaces" "IRequirementCatalogApiClient; IRequirementTraceabilityApiClient; IRequirementLayerApiClient; IRequirementRecoveryApiClient; IRequirementDocumentApiClient; IUseCaseApiClient; IRequirementAuditApiClient; IRequirementIdentifierGenerator"
                        "Compatibility" "The existing IRequirementsApiClient remains until consumers migrate; do not duplicate behavior in host adapters"
                        "Requirements" "FR-WEB-005 through FR-WEB-014"
                    }
                }

                targetCqrsMessages = component "Target Requirements CQRS Messages" "Commands and queries carrying primitives or target DTOs only. No ViewModel references, HTTP types, or host services." "Planning definitions only" "Proposed,CQRS" {
                    properties {
                        "Overview and catalog queries" "GetRequirementsOverviewQuery; ListRequirementsQuery; GetRequirementQuery"
                        "Catalog commands" "CreateRequirementCommand; UpdateRequirementCommand; DeleteRequirementCommand; CreateRequirementsBatchCommand; UpdateRequirementsBatchCommand; CopyAcceptanceCriteriaFromTodoCommand"
                        "Identifier query" "GenerateRequirementIdentifierQuery"
                        "Traceability queries/commands" "GetRequirementTraceabilityQuery; UpsertRequirementMappingCommand; DeleteRequirementMappingCommand; LinkUseCaseToRequirementCommand; UnlinkUseCaseFromRequirementCommand"
                        "Layer queries/commands" "ListRequirementLayersQuery; GetEffectiveRequirementsQuery; SetCurrentRequirementLayerCommand; CreateRequirementLayerCommand; UpdateRequirementLayerCommand"
                        "Recovery queries/commands" "PlanRequirementRecoveryQuery; ApplyRequirementRecoveryCommand; GetRequirementRecoveryRunQuery"
                        "Document queries/commands" "IngestRequirementsDocumentCommand; GenerateRequirementsDocumentQuery"
                        "Use-case queries/commands" "ListUseCasesQuery; GetUseCaseQuery; GetUseCaseCoverageQuery; CreateUseCaseCommand; UpdateUseCaseCommand; DeleteUseCaseCommand; SetUseCaseApprovalCommand; SetUseCaseProductCommand; GetUseCaseDiagramQuery; SaveUseCaseDiagramCommand; GenerateUseCaseDiagramQuery"
                        "Audit query" "ListRequirementAuditEventsQuery"
                    }
                }

                targetHandlers = component "Target Requirements Handlers" "Own application behavior, authorization, validation sequencing, refresh/invalidation outcomes, and transport-neutral result mapping." "Planning definitions only" "Proposed,CQRS" {
                    properties {
                        "Rules" "Handlers call service ports; handlers never mutate ViewModels; reads and writes enforce McpArea.Requirements policies"
                        "Identifier flow" "Validate entered ID or generate candidate; validate grammar; check collision; return editable candidate; create only after confirmation"
                        "Audit gap" "Return authoritative-unavailable until the QBrain audit query contract exists"
                    }
                }

                targetViewModels = component "Reusable Requirements ViewModels" "Bindable projections and UI-only state that dispatch CQRS and remain reusable across Web, Hybrid, Director, and future shells." "Planning definitions only" "Proposed,ViewModel" {
                    properties {
                        "Definitions" "RequirementsShellViewModel; RequirementsOverviewViewModel; RequirementCatalogViewModel; RequirementEditorViewModel; RequirementTraceabilityViewModel; RequirementLayersViewModel; RequirementLayerEditorViewModel; RequirementRecoveryViewModel; RequirementDocumentsViewModel; UseCaseCatalogViewModel; UseCaseEditorViewModel; UseCaseDiagramViewModel; RequirementAuditViewModel"
                        "Rules" "No network/filesystem/process/service construction; preserve filters and safe draft state; expose resolver/readiness gates for dynamic workspace and mutation readiness"
                        "Requirements" "FR-WEB-004 through FR-WEB-015"
                    }
                }

                targetOperationState = component "Requirements Operation State" "Shared loading, empty, stale, disconnected, partial failure, validation, permission, conflict, and retry state projected by ViewModels." "Planning definitions only" "Proposed" {
                    properties {
                        "Definition" "RequirementOperationState<T>; RequirementDraftState; RequirementFilterState; RequirementRefreshScope"
                        "Requirement" "FR-WEB-015"
                    }
                }

                hostComposition -> dispatcher "Registers"
                dispatcher -> currentRequirementsHandlers "Dispatches current messages to"
                currentRequirementsHandlers -> currentRequirementsContracts "Uses current service port and DTOs"
                currentRequirementsViewModels -> dispatcher "Dispatches current commands and queries"

                dispatcher -> targetHandlers "Will dispatch target messages to" "" "Proposed"
                targetCqrsMessages -> dispatcher "Will be dispatched by" "" "Proposed"
                targetHandlers -> targetServicePorts "Will depend on" "" "Proposed"
                targetHandlers -> targetDomainContracts "Will return and consume" "" "Proposed"
                targetViewModels -> targetCqrsMessages "Will construct and project" "" "Proposed"
                targetViewModels -> targetOperationState "Will expose" "" "Proposed"
                targetViewModels -> workspaceContext "Will resolve active workspace and invalidation version from" "" "Proposed"
                targetDomainContracts -> currentRequirementsContracts "Will replace or expand without duplicating behavior" "" "Proposed"
            }

            director = container "Director CLI and TUI" "Cross-platform terminal host that consumes UI.Core through singleton composition and Director-specific API, auth, workspace, and UI dispatcher adapters." ".NET 10 console/TUI and .NET tool, McpServerManager.Director" "Current,Executable" {
                directorShell = component "Director Shell" "CLI commands and Terminal.Gui screens bound to shared ViewModels." "System.CommandLine and Terminal.Gui" "Current"
                directorComposition = component "Director Composition Root" "Creates control/workspace contexts, singleton UI.Core graph, authorization, and Director adapters." "DirectorServiceRegistration" "Current"
                directorRequirementsAdapter = component "Current Director Requirements Adapter" "Maps QBrain typed-client objects to the current minimal requirements contracts." "RequirementsApiClientAdapter" "Current,CurrentLimited" {
                    properties {
                        "Known debt" "Workspace assignment methods currently return simulated success and do not perform a server mutation"
                        "Migration rule" "Adopt target ports incrementally while preserving current Director behavior and avoiding Web-specific dependencies"
                    }
                }
                directorComposition -> directorShell "Registers"
                directorComposition -> directorRequirementsAdapter "Registers"
            }

            webToolLauncher -> linuxWebHost "Selects and starts on Linux x64" "Child process"
            webToolLauncher -> windowsHybridHost "Selects and starts on Windows x64" "Child process"
            linuxWebHost -> webRuntime "Loads and hosts" ".NET assembly"
            windowsHybridHost -> webRuntime "Loads and hosts" ".NET assembly and BlazorWebView"
            webRuntime -> uiCore "Uses shared CQRS, ports, state, and ViewModels" ".NET project/package reference"
            director -> uiCore "Uses shared CQRS, ports, state, and ViewModels" ".NET project/package reference"
            directorRequirementsAdapter -> currentRequirementsContracts "Implements current port"
            requirementsPages -> targetViewModels "Will bind and dispatch through" "" "Proposed"
            requirementsPages -> uiCore "Will dispatch requirements commands and queries through" ".NET API" "Proposed"
            uiCore -> requirementsWebAdapters "Will resolve interface-segregated requirements ports to" "Dependency injection" "Proposed"
            uiCore -> quadBrainIdentifierAdapter "Will resolve IRequirementIdentifierGenerator to" "Dependency injection" "Proposed"
            targetServicePorts -> requirementsWebAdapters "Will resolve to scoped Web implementations" "Dependency injection" "Proposed"
            targetServicePorts -> directorRequirementsAdapter "Can resolve to Director implementations where parity is required" "Dependency injection" "Proposed"
            targetServicePorts -> quadBrainIdentifierAdapter "IRequirementIdentifierGenerator will resolve to" "Dependency injection" "Proposed"
        }

        qbrain = softwareSystem "QBrain.AI MCP Server" "Workspace-scoped source of truth for requirements, mappings, layers, recovery, documents, use cases, diagrams, authorization, and other management data." "External,Current" {
            qbrainApi = container "QBrain HTTP API" "Authenticated workspace-aware REST entry point used by typed clients." "ASP.NET Core HTTP/JSON" "External,Current"
            requirementService = container "Requirements Service" "Owns FR/TR/TEST CRUD, structured criteria, mappings, layers, effective resolution, recovery, ingest, and generation." ".NET services and persistence" "External,Current"
            useCaseService = container "Use Case Service" "Owns use-case aggregates, actors, flows, steps, FR Realizes links, lifecycle, product membership, coverage, graph persistence, and diagram generation." ".NET services and persistence" "External,Current"
            workspaceService = container "Workspace Service" "Owns workspace metadata and the workspace-selected current requirement layer." ".NET services and persistence" "External,Current"
            auditQueryService = container "Requirements Audit Query Service" "Proposed durable, workspace-scoped query surface spanning requirement CRUD, mappings, layers, documents, use cases, diagrams, and recovery." "Required QBrain dependency" "External,Proposed,Gap" {
                properties {
                    "Status" "Not exposed by the inspected QBrain API"
                    "Required result" "timestamp, workspace, actor/client, operation, target, outcome, correlation, before/after/error detail"
                    "Requirement" "FR-WEB-014"
                }
            }
            qbrainData = container "QBrain Workspace Data Store" "Durable workspace-scoped requirements, mappings, layer metadata, recovery runs, use cases, diagrams, and existing audit records." "Relational database" "External,Current,Database"

            qbrainApi -> requirementService "Routes requirements operations"
            qbrainApi -> useCaseService "Routes use-case operations"
            qbrainApi -> workspaceService "Routes workspace/current-layer operations"
            qbrainApi -> auditQueryService "Will route authoritative audit queries" "" "Proposed"
            requirementService -> qbrainData "Reads and writes workspace requirements"
            useCaseService -> qbrainData "Reads and writes use cases and diagrams"
            workspaceService -> qbrainData "Reads and writes workspace layer selection"
            auditQueryService -> qbrainData "Will query durable mutation events" "" "Proposed"
        }

        quadBrain = softwareSystem "QuadBrain Service" "Workspace-authenticated OpenAI-compatible generation service used only to propose a requirement identifier when the author leaves the ID blank." "External,Current" {
            chatCompletions = container "Chat Completions API" "Accepts requirement kind, title, workspace, and scope context and returns one candidate identifier." "POST /v1/chat/completions" "External,Current"
        }

        identityProvider = softwareSystem "OIDC Identity Provider" "Authenticates interactive Web users and issues access tokens and role claims forwarded to QBrain." "External,Current"
        nuget = softwareSystem "NuGet.org" "Distributes SharpNinja.McpServer.Web with the generic launcher and Windows/Linux runtime payloads." "External,Current"

        operator -> webRuntime "Uses current management features through browser or Hybrid WebView" "Interactive UI"
        requirementsAuthor -> requirementsPages "Will author requirements, criteria, documents, use cases, and diagrams" "Interactive UI" "Proposed"
        requirementsAnalyst -> requirementsPages "Will inspect and repair quality and traceability" "Interactive UI" "Proposed"
        requirementsAdministrator -> requirementsPages "Will manage layers and effective scope" "Interactive UI" "Proposed"
        recoveryOperator -> requirementsPages "Will dry-run, apply, and verify exceptional recovery" "Interactive UI" "Proposed"
        requirementsReviewer -> requirementsPages "Will review authoritative audit and operational states" "Interactive UI" "Proposed"

        linuxWebHost -> identityProvider "Uses OIDC authorization-code flow when configured" "OIDC"
        windowsHybridHost -> identityProvider "Projects Hybrid authentication state" "OIDC/local host state"
        webMcpContext -> qbrainApi "Calls with active workspace plus bearer token or API key" "HTTPS/JSON"
        webMcpContext -> qbrain "Calls the active workspace QBrain service" "HTTPS/JSON"
        directorRequirementsAdapter -> qbrainApi "Calls through Director active-workspace or control client" "HTTPS/JSON"
        directorRequirementsAdapter -> qbrain "Calls the active workspace QBrain service" "HTTPS/JSON"
        quadBrainIdentifierAdapter -> chatCompletions "Will request a candidate identifier" "HTTPS/JSON" "Proposed"
        quadBrainIdentifierAdapter -> quadBrain "Will request a candidate identifier" "HTTPS/JSON" "Proposed"
        webToolLauncher -> nuget "Is packaged and installed from" ".NET tool package"
        mcpManager -> qbrain "Uses workspace-scoped management APIs" "HTTPS/JSON"
        mcpManager -> quadBrain "Uses identifier generation when an author leaves an ID blank" "HTTPS/JSON" "Proposed"
        mcpManager -> identityProvider "Authenticates interactive users" "OIDC"
        nuget -> mcpManager "Distributes the mcp-web tool package" ".NET tool package"

        deploymentEnvironment "Windows x64" {
            deploymentNode "Windows x64 Workstation" "Operator workstation with a user-local .NET tool installation." "Windows x64" {
                deploymentNode "User-local .NET Tool Store" {
                    containerInstance webToolLauncher
                }
                deploymentNode "McpServerManager.Web.Hybrid Process" {
                    containerInstance windowsHybridHost
                    containerInstance webRuntime
                    containerInstance uiCore
                    infrastructureNode "BlazorWebView" "Native WebView rendering local Razor UI." "WebView2"
                }
            }
            deploymentNode "QBrain Host" "Remote or local QBrain.AI service host." "Server" {
                containerInstance qbrainApi
                containerInstance requirementService
                containerInstance useCaseService
                containerInstance workspaceService
                containerInstance auditQueryService
                containerInstance qbrainData
            }
        }

        deploymentEnvironment "Linux x64" {
            deploymentNode "Linux x64 Workstation" "Operator workstation or server with a user-local .NET tool installation." "Linux x64" {
                deploymentNode "User-local .NET Tool Store" {
                    containerInstance webToolLauncher
                }
                deploymentNode "McpServerManager.Web Process" {
                    containerInstance linuxWebHost
                    containerInstance webRuntime
                    containerInstance uiCore
                    infrastructureNode "Kestrel" "Loopback or configured HTTP listener." "ASP.NET Core"
                }
                infrastructureNode "Web Browser" "Renders the interactive server UI." "Modern browser"
            }
            deploymentNode "QBrain Host" "Remote or local QBrain.AI service host." "Server" {
                containerInstance qbrainApi
                containerInstance requirementService
                containerInstance useCaseService
                containerInstance workspaceService
                containerInstance auditQueryService
                containerInstance qbrainData
            }
        }
    }

    views {
        systemContext mcpManager "SystemContext" {
            include *
            autoLayout lr
        }

        container mcpManager "Containers" {
            include *
            autoLayout lr
        }

        component webRuntime "WebRuntimeComponents" {
            include *
            autoLayout lr
        }

        component uiCore "UiCoreComponents" {
            include *
            autoLayout lr
        }

        component director "DirectorComponents" {
            include *
            autoLayout lr
        }

        container qbrain "QBrainContainers" {
            include *
            autoLayout lr
        }

        dynamic webRuntime "UC10230AuthorRequirement" {
            requirementsAuthor -> requirementsPages "1. Opens or edits an FR, TR, or TEST draft"
            requirementsPages -> uiCore "2. Binds reusable editor state and dispatches identifier, validation, and save requests"
            uiCore -> quadBrainIdentifierAdapter "3. Resolves blank-ID generation only when needed"
            quadBrainIdentifierAdapter -> quadBrain "4. Requests one candidate ID with workspace context"
            uiCore -> requirementsWebAdapters "5. Resolves the catalog service port"
            requirementsWebAdapters -> webMcpContext "6. Obtains the active-workspace client and identity"
            webMcpContext -> qbrain "7. Sends the validated create or update request for atomic persistence"
            autoLayout lr
        }

        dynamic webRuntime "UC10231AnalyzeCoverage" {
            requirementsAnalyst -> requirementsPages "1. Opens overview or traceability with filters"
            requirementsPages -> uiCore "2. Loads reusable quality, mapping, criteria, use-case, and diagram projections"
            uiCore -> requirementsWebAdapters "3. Resolves traceability and use-case service ports"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Reads native coverage or applies a supported mapping or Realizes repair"
            autoLayout lr
        }

        dynamic webRuntime "UC10232ManageLayers" {
            requirementsAdministrator -> requirementsPages "1. Opens layer catalog, editor, or effective preview"
            requirementsPages -> uiCore "2. Projects layer state, immutable fields, scope, and readiness"
            uiCore -> requirementsWebAdapters "3. Resolves layer and workspace-current-layer ports"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Creates or updates metadata, selects the current layer, or resolves the effective set"
            autoLayout lr
        }

        dynamic webRuntime "UC10233ExceptionalRecovery" {
            recoveryOperator -> requirementsPages "1. Supplies an exact recovery payload and idempotency key"
            requirementsPages -> uiCore "2. Preserves payload, plan, hash, confirmation, replay, and conflict state"
            uiCore -> requirementsWebAdapters "3. Resolves the recovery service port"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Dry-runs, atomically applies, or retrieves the durable recovery run"
            autoLayout lr
        }

        dynamic webRuntime "UC10234Documents" {
            requirementsAuthor -> requirementsPages "1. Selects confirmed ingest or document generation"
            requirementsPages -> uiCore "2. Preserves input, confirmation, result, and download state"
            uiCore -> requirementsWebAdapters "3. Resolves the document service port"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Applies confirmed Markdown or wiki ingest, or generates workspace-scoped output"
            autoLayout lr
        }

        dynamic webRuntime "UC10235UseCasesAndDiagrams" {
            requirementsAuthor -> requirementsPages "1. Opens use-case catalog, aggregate editor, or diagram editor"
            requirementsPages -> uiCore "2. Projects aggregate, lifecycle, flow, link, graph, and unsaved-change state"
            uiCore -> requirementsWebAdapters "3. Resolves the use-case service port"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Executes aggregate, Realizes, approval, product, graph, or diagram generation behavior"
            autoLayout lr
        }

        dynamic webRuntime "UC10236AuditAndHealth" {
            requirementsReviewer -> requirementsPages "1. Opens audit or an operational-state view"
            requirementsPages -> uiCore "2. Projects filters, availability, stale, disconnected, partial, or denied state"
            uiCore -> requirementsWebAdapters "3. Resolves the audit service port only when QBrain exposes it"
            requirementsWebAdapters -> webMcpContext "4. Uses the active-workspace client"
            webMcpContext -> qbrain "5. Requests durable mutation events, or returns authoritative-unavailable while the dependency is absent"
            autoLayout lr
        }

        deployment mcpManager "Windows x64" "WindowsX64Deployment" {
            include *
            autoLayout lr
        }

        deployment mcpManager "Linux x64" "LinuxX64Deployment" {
            include *
            autoLayout lr
        }

        styles {
            element "Person" {
                shape Person
                background #0b4884
                color #ffffff
            }
            element "Software System" {
                background #1168bd
                color #ffffff
            }
            element "Container" {
                background #438dd5
                color #ffffff
            }
            element "Component" {
                background #85bbf0
                color #111111
            }
            element "External" {
                background #6b7280
                color #ffffff
            }
            element "Database" {
                shape Cylinder
            }
            element "SharedLibrary" {
                shape Hexagon
            }
            element "Executable" {
                shape RoundedBox
            }
            element "Proposed" {
                background #fff3bf
                color #3d2c00
                border dashed
            }
            element "Gap" {
                background #ffd8d8
                color #7f1d1d
                border dashed
            }
            element "CurrentLimited" {
                background #ffe8cc
                color #7c2d12
            }
            element "Interface" {
                shape Hexagon
            }
            element "CQRS" {
                shape Component
            }
            element "ViewModel" {
                shape Component
            }
            relationship "Proposed" {
                color #b7791f
                style dashed
            }
            relationship "Relationship" {
                color #4b5563
                routing Orthogonal
            }
        }
    }

    properties {
        "structurizr.dsl.source" "docs/architecture/mcp-web/structurizr/workspace.dsl"
        "architecture.status" "Planning only; implementation plan not approved"
        "architecture.currentSourceDate" "2026-11-16"
        "architecture.requirements" "FR-WEB-004; FR-WEB-005; FR-WEB-006; FR-WEB-007; FR-WEB-008; FR-WEB-009; FR-WEB-010; FR-WEB-011; FR-WEB-012; FR-WEB-013; FR-WEB-014; FR-WEB-015"
        "architecture.useCases" "10230 through 10236"
    }
}
