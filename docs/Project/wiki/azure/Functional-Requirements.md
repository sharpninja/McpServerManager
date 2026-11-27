# Functional Requirements (QBrain.AI)

## FR1. FR1.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR2. FR2.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR3. FR3.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR4. FR4.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR5. FR5.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR6. FR6.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR7. FR7.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR8. FR8.

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-AUTH-CACHE-001 Shared workspace authentication token cache

Applications launched in a workspace must reuse a valid cached identity token, delete expired cached tokens, and cache newly obtained identity tokens in workspace-scoped shared auth storage.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] When launched in a workspace with a valid cached token, the app authenticates with that token without forcing a new identity-server login.
- [ ] When the cached token is expired, the app deletes it and falls back to the normal login flow.
- [ ] After identity-server login succeeds in a workspace, the token is saved in workspace-scoped shared auth storage for reuse by other apps.

## FR-DEPS-UPGRADE-001 Dependencies current and mutually compatible

All NuGet dependencies in McpServerManager are at the highest stable version mutually compatible with net10.0 targets and each other, per the locked table in the 2026-07-08 dependency upgrade plan. Holds (FluentAssertions 7.x license; latest-stable-only ceilings) are documented with reasons.
Scope: layer-1+

## FR-DIRECTOR-001 Cross-platform Director dotnet tool

The Director command must install as one dotnet tool package that runs the correct packaged executable on supported Windows x64 and Linux x64 hosts while preserving the director command and forwarded arguments.
Scope: layer-1+
**Acceptance Criteria:**
- [x] The package installs one portable director command and includes both Windows x64 and Linux x64 executable payloads. (evidence: SharpNinja.McpServer.Director.0.6.17.nupkg and installed tool store contain McpServerManager.Director.Tool.dll, runtimes/win-x64/director.exe, and runtimes/linux-x64/director.)
- [x] Invoking director selects the payload for the current supported host and forwards arguments without shell parsing. (evidence: DirectorToolLauncherTests passed 7/7; director --help exited 0 on Windows; the package launcher --help exited 0 in Pengwin Linux.)

## FR-DIRECTOR-002 Register a workspace from Director without a marker

Allow Director to register a local workspace through QBrain when launched outside a marked workspace.
Scope: layer-1+
**Acceptance Criteria:**
- [x] With no workspace marker, Director requests GET /api-key directly from the selected QBrain server on demand and keeps the key in memory. (evidence: Director HV Round 2 AGREE (100% accuracy and 100% completeness, 10 PASS). MCP session Codex-20261127T003431Z-plugin-session, turn req-20261127T003531Z-prompt-3df9.)
- [x] Markerless add-workspace sends the issued key in X-Api-Key and the target directory in the registration body to the same QBrain server. On success it verifies the new marker and server nonce. (evidence: Director HV Round 2 AGREE (100% accuracy and 100% completeness, 10 PASS). MCP session Codex-20261127T003431Z-plugin-session, turn req-20261127T003531Z-prompt-3df9.)
- [x] Registration retains same-server marker credentials and existing server selection. Help requires no network request. (evidence: Director HV Round 2 AGREE (100% accuracy and 100% completeness, 10 PASS). MCP session Codex-20261127T003431Z-plugin-session, turn req-20261127T003531Z-prompt-3df9.)
- [x] Lookup and registration failures return a nonzero exit with a credential-free diagnostic. Failures to look up a key do not send a registration request. (evidence: Director HV Round 2 AGREE (100% accuracy and 100% completeness, 10 PASS). MCP session Codex-20261127T003431Z-plugin-session, turn req-20261127T003531Z-prompt-3df9.)

## FR-E1-001 FR-E1-001

Placeholder requirement backfilled for TODO link FR-E1-001.
Scope: layer-1+

## FR-E1-002 FR-E1-002

Placeholder requirement backfilled for TODO link FR-E1-002.
Scope: layer-1+

## FR-E1-003 FR-E1-003

Placeholder requirement backfilled for TODO link FR-E1-003.
Scope: layer-1+

## FR-E1-004 FR-E1-004

Placeholder requirement backfilled for TODO link FR-E1-004.
Scope: layer-1+

## FR-E1-005 FR-E1-005

Placeholder requirement backfilled for TODO link FR-E1-005.
Scope: layer-1+

## FR-GEN-001 Generate Document Test

FR for document generation test
Scope: layer-1+

## FR-MCP-TRIAGE-002 FR-MCP-TRIAGE-002

Placeholder requirement backfilled for TODO link FR-MCP-TRIAGE-002.
Scope: layer-1+

## FR-PUBLISH-TOOLS-001 Publish Director and mcp-web tools to NuGet.org

One NUKE target publishes both SharpNinja.McpServer.Director and SharpNinja.McpServer.Web as .NET tools at the same requested package version.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] PublishTools packs both existing tool projects and pushes exactly their two generated .nupkg files to NuGet.org.
- [ ] Missing publication credentials fail before package or local tool changes, and WhatIf performs no publication.

## FR-RTUI-001 FR-RTUI-001

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-002 FR-RTUI-002

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-003 FR-RTUI-003

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-004 FR-RTUI-004

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-005 FR-RTUI-005

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-006 FR-RTUI-006

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-101 FR-RTUI-101

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-102 FR-RTUI-102

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-103 FR-RTUI-103

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-104 FR-RTUI-104

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-105 FR-RTUI-105

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-106 FR-RTUI-106

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-107 FR-RTUI-107

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-108 FR-RTUI-108

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-109 FR-RTUI-109

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-110 FR-RTUI-110

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-111 FR-RTUI-111

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-112 FR-RTUI-112

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-113 FR-RTUI-113

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-114 FR-RTUI-114

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-115 FR-RTUI-115

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-116 FR-RTUI-116

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-RTUI-117 FR-RTUI-117

Placeholder requirement backfilled by DB-FK-001.
Scope: layer-1+

## FR-TEST-001 FR-TEST-001

Placeholder requirement backfilled for TODO link FR-TEST-001.
Scope: layer-1+

## FR-TEST-002 FR-TEST-002

Placeholder requirement backfilled for TODO link FR-TEST-002.
Scope: layer-1+

## FR-TRIAGE-001 Triage dashboard tab

Show the triage queue, report group queue, run history with results, and open TODO items created by triage in Director and MCP Web.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] Director and MCP Web expose a Triage tab/page with triage queue, report group queue, run history, and open triage-created TODO sections.
- [ ] Open triage-created TODO rows navigate to the TODO view in the TODO's workspace and select the target TODO.

## FR-TRIAGE-002 Web triage multi-row grouping

MCP Web triage dashboard must let users select multiple triage rows or groups and move/consolidate them into report groups without leaving the triage page.
Scope: layer-1+

## FR-VM-CQRS-ANDROIDVOICE-001 Android voice host-composed services

Android voice views must obtain speech recognition, text-to-speech, audio focus, and wake word services from host composition instead of constructing platform services directly.
Scope: layer-1+

## FR-VM-CQRS-EVENTS-001 Agent event listener extraction

Agent event listener behavior must live outside MainWindowViewModel while preserving actionable-event filtering, status updates, reconnect behavior, notifications, and cancellation.
Scope: layer-1+

## FR-WEB-001 MCP Web desktop hybrid host

McpServer must provide a Blazor Hybrid desktop host for the existing mcp-web experience so users can run the web UI as a local desktop application without duplicating page behavior.
Scope: layer-1+
**Acceptance Criteria:**
- [x] A new Blazor Hybrid host project starts and renders the existing mcp-web UI shell/components. (evidence: src/McpServerManager.Web.Hybrid/McpServerManager.Web.Hybrid.csproj)
- [x] The host shares services, routing, and configuration behavior with mcp-web wherever practical instead of forking feature pages. (evidence: src/McpServerManager.Web.Hybrid/Components/HybridRoot.razor; src/McpServerManager.Web/Routes.razor)
- [x] The project is included in the solution and can be built by targeted validation. (evidence: McpServerManager.sln; dotnet build src/McpServerManager.Web.Hybrid/McpServerManager.Web.Hybrid.csproj --no-restore)

## FR-WEB-002 Memory details raw and rendered Markdown views

The Memory details page must let users switch between editable raw memory text and a rendered Markdown preview without changing the stored text.
Scope: layer-1+
**Acceptance Criteria:**
- [x] Memory details exposes Raw and Rendered tabs with Raw selected initially. (evidence: src/McpServerManager.Web/Pages/Memory/MemoryDetail.razor; MemoryDetailPage_SwitchesBetweenEditableRawText_AndSafeRenderedMarkdown)
- [x] Raw remains editable subject to existing authorization and Rendered displays the current editor text. (evidence: src/McpServerManager.Web/Pages/Memory/MemoryDetail.razor; MemoryDetailPage_SwitchesBetweenEditableRawText_AndSafeRenderedMarkdown)
- [x] Rendered Markdown cannot execute embedded HTML or scripts. (evidence: DisableHtml pipeline in MemoryDetail.razor; bUnit script suppression assertion)

## FR-WEB-003 Cross-platform mcp-web tool package

The SharpNinja.McpServer.Web dotnet tool package must contain runnable Windows x64 and Linux x64 Web UI payloads behind one mcp-web command that selects the correct payload for the current operating system.
Scope: layer-1+
**Acceptance Criteria:**
- [x] The nupkg contains a win-x64 Hybrid executable payload and a linux-x64 Web executable payload. (evidence: Package and installed-store inspection found the Windows PE McpServerManager.Web.Hybrid.exe and Linux ELF McpServerManager.Web payloads.)
- [x] DotnetToolSettings points mcp-web to a portable generic launcher rather than a platform-specific executable. (evidence: DotnetToolSettings.xml names McpServerManager.Web.Tool.dll with Runner dotnet.)
- [x] The launcher forwards all command-line arguments and returns the selected child process exit code. (evidence: WebToolLauncherTests argument-forwarding and child-exit-code cases passed.)

## FR-WEB-004 Workspace-scoped requirements console

McpServer Web must provide a Requirements subsystem within the shared application shell that scopes every view and operation to the active workspace and presents requirements health, coverage, recent activity, and navigation to all requirements capabilities.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The primary Web navigation exposes Requirements and the Requirements shell visibly identifies the active workspace on every subsystem page.
- [ ] The overview reports QBrain-derived FR, TR, TEST, use-case, traceability, acceptance-criteria, and diagram coverage without inventing unsupported metrics.
- [ ] Overview actions navigate to catalog, traceability, layers, recovery, documents, use cases, diagrams, and audit while preserving workspace scope.
- [ ] Changing the active workspace invalidates stale requirements state and reloads the overview and current subsystem view for the new workspace.

## FR-WEB-005 Requirement catalog and lifecycle management

Authorized users must be able to browse, filter, inspect, create, edit, batch-manage, and delete Functional, Technical, and Testing requirements through Web using QBrain as the source of truth.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The catalog provides FR, TR, and TEST views with text, status, priority, layer, coverage, and gap filters backed by QBrain query results.
- [ ] The editor round-trips each requirement kind's native fields, preserves raw Markdown, validates inline, and warns before discarding unsaved changes.
- [ ] Create, update, and supported atomic batch operations use QBrain mutation contracts and refresh the affected catalog and detail state after success.
- [ ] Hard deletion requires explicit confirmation naming the requirement and reports QBrain conflict, permission, and validation errors without losing edits.

## FR-WEB-006 QuadBrain-assisted requirement identifier creation

When a new requirement has no user-supplied identifier, Web must ask the existing workspace-authenticated QuadBrain chat-completions service to create a canonical candidate identifier before invoking the normal QBrain requirement-create operation.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The new-requirement ID field is optional and editable until submission; a valid user-entered ID bypasses generation.
- [ ] When the ID is blank, Web sends requirement kind, title, workspace, and layer context to the workspace-token-authenticated POST /v1/chat/completions service.
- [x] Web validates the returned candidate against the kind-specific identifier grammar and checks QBrain for an existing collision before enabling creation. (evidence: Requirements Phase 1 Round 7 terminal AGREE (100% accuracy and 100% completeness), criterion AC-WEB-006-03. Verdict: F:/GitHub/McpServerManager/docs/receipts/hv/phase1-r7-20261127T005522/verdict.json | SHA-256: 08144C2856871725147D2FC0960F58A70A3ABB04A7744A23058ACC400D00F0FB | MCP review session: Codex-20261127T070259Z-webreqs-r7-review | request: req-20261127T070259Z-webreqs-r7-review.)
- [ ] The generated candidate remains editable and visible for confirmation, and Web calls the normal create API only with the final confirmed ID.
- [ ] Generation, validation, or collision failures preserve the unsaved form and provide an actionable error without creating a requirement.

## FR-WEB-007 Structured acceptance criteria authoring

Web must let authorized users author and maintain QBrain structured acceptance criteria on FR, TR, and TEST records and expose their completion state wherever requirements quality is assessed.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] Requirement editors support criterion ID, text, satisfied state, and optional evidence using the native QBrain acceptance-criterion shape.
- [ ] Adding, editing, reordering, satisfying, and removing criteria round-trips without changing unrelated requirement fields.
- [ ] When supported by QBrain, users can copy acceptance criteria from a TODO and review the copied criteria before saving the requirement.
- [ ] Overview, catalog, and traceability views display criterion completion counts derived from stored criteria and update after mutations.

## FR-WEB-008 Requirements traceability and gap repair

Web must provide an actionable traceability view that combines FR-to-TR and FR-to-TEST mappings, structured acceptance-criteria completion, and related use-case Realizes links so users can identify and repair coverage gaps.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The matrix presents each FR with linked TR IDs, linked TEST IDs, acceptance-criteria completion, and related use cases from QBrain.
- [ ] Users can filter by identifier, status, layer, missing TR, missing TEST, incomplete criteria, missing use case, and diagram coverage without losing their filter state during detail navigation.
- [ ] Authorized users can create or remove supported mappings and Realizes links from an identified gap and receive conflict or validation feedback inline.
- [ ] Coverage summaries refresh from QBrain after a mapping or use-case link changes and never treat browser-only state as authoritative.

## FR-WEB-009 Requirement layers and effective-set inspection

Web must let users inspect the workspace requirement-layer catalog, select or preview a current layer, maintain mutable layer metadata, and understand the effective FR, TR, TEST, and mappings produced by QBrain scope resolution.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The layers page lists QBrain layer key, order, name, description, scope end, ownership, and timestamps and clearly identifies the current or previewed layer.
- [ ] Authorized users can create layers and update supported metadata while immutable key and order fields remain read-only after creation.
- [ ] Requirement editors expose scope start and optional scope end layer keys and validate that selected keys exist.
- [ ] The effective view shows QBrain-resolved FR, TR, TEST, mappings, and contributing products for the selected layer and reloads after relevant changes.

## FR-WEB-010 Safe exceptional requirement recovery

Web must provide a clearly bounded recovery workflow for restoring verified FR, TR, and TEST rows after data loss, malformed migration, synchronization failure, or store repair using QBrain dry-run, atomic apply, idempotency, replay, conflict, and run lookup capabilities.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] Recovery is labeled as exceptional repair and directs routine requirement changes to the catalog editor.
- [ ] The dry run submits the exact caller-supplied FR, TR, and TEST recovery payload and displays QBrain create, update, unchanged, and validation actions before apply.
- [ ] Apply uses the same idempotency key and payload hash as the reviewed dry run and reports atomic success or failure without implying partial restoration.
- [ ] A same-key same-payload retry is shown as a replay, while a same-key different-payload retry is shown as a conflict requiring a new key.
- [ ] The UI can retrieve a stored recovery run and does not imply recovery support for mappings, deletion, notes, criteria, or scope fields that QBrain recovery does not carry.

## FR-WEB-011 Requirements document ingest and generation

Web must let authorized users ingest supported Markdown or wiki requirement documents into QBrain and let users generate and download workspace-scoped functional, technical, testing, mapping, matrix, and complete requirement outputs.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The ingest workflow accepts supported Markdown and wiki inputs, explains that current QBrain ingest applies directly, and requires explicit confirmation before submission.
- [ ] Ingest results show created, updated, deleted, skipped, and error outcomes supplied by QBrain without presenting an unsupported preview as authoritative.
- [ ] Generation supports functional, technical, testing, mapping, matrix, and all document types in the formats exposed by QBrain.
- [ ] Generated content or export metadata is downloadable and restricted to the active workspace, with permission and generation failures reported clearly.

## FR-WEB-012 Use-case aggregate management and FR realization

Web must expose QBrain workspace use cases as first-class requirements artifacts, including catalog, aggregate editing, actors, ordered flows and steps, supporting details, lifecycle, product membership, and FR Realizes links.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The use-case catalog lists QBrain use cases with title, scope, priority, approval, product, Realizes coverage, and diagram status and supports search and coverage filters.
- [ ] Authorized users can create, inspect, update, and delete use cases and manage preconditions, postconditions, actors, ordered flows, steps, special requirements, and extension points supported by QBrain.
- [ ] Users can create and remove FR Realizes links, see linked FR details from either side, and refresh native QBrain coverage summaries.
- [ ] Approval transitions and product membership use QBrain lifecycle operations, display resulting version state, and surface conflicts or permission failures.

## FR-WEB-013 Use-case diagram authoring and export

Web must provide a persisted QBrain UML use-case graph editor and generated sequence-diagram views, with Mermaid and PlantUML exports that remain traceable to the selected use-case aggregate.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] The diagram page loads and saves the selected use case's schema-v1 graph with system boundary, actor nodes, use-case nodes, positions, and supported edge types.
- [ ] Authorized users can add, move, edit, connect, and remove supported graph elements with validation and unsaved-change protection.
- [ ] Mermaid and PlantUML use-case exports are generated from the persisted graph, while sequence views are generated from the current use-case flows and steps.
- [ ] Diagram errors, unsupported relationships, stale aggregate changes, and missing graph states are presented without discarding the last valid diagram.

## FR-WEB-014 Authoritative requirements mutation audit history

Web must provide a workspace-scoped audit view backed by durable QBrain-authored events that answers who changed what, when, through which operation, and with what outcome across requirement CRUD, mappings, layers, documents, use cases, diagrams, and recovery.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] Audit rows originate from a durable QBrain query surface and include workspace, timestamp, actor or client identity, operation, target, outcome, and correlation identifiers.
- [ ] Users can filter audit history by time, actor, operation, target kind or ID, and outcome and can inspect available before, after, error, and correlation details.
- [ ] Recovery runs and ordinary mutations appear in one coherent accountability timeline without Web fabricating events from browser activity.
- [ ] Until the required QBrain audit endpoint exists, Web presents the capability as unavailable rather than displaying incomplete local history as authoritative.

## FR-WEB-015 Accessible requirements operational states and authorization

Every Requirements subsystem view must provide accessible, recoverable loading, empty, stale, disconnected, partial-failure, validation, and permission-denied states while enforcing QBrain read and write authorization boundaries.
Scope: layer-1+
**Acceptance Criteria:**
- [ ] Each requirements view has distinct loading, empty, disconnected, stale, partial-failure, validation-error, and permission-denied presentations with an appropriate next action.
- [ ] Read-only users can browse, filter, inspect effective sets, generate permitted documents, and inspect recovery runs while mutation controls are disabled or absent according to authorization.
- [ ] Retry and refresh actions preserve safe filter or editor context, and stale-data warnings prevent users from mistaking cached state for current QBrain state.
- [ ] Tabs, forms, tables, dialogs, diagrams, notices, and validation summaries are keyboard operable, have visible focus, and expose meaningful accessible names and status announcements.

## FR-WEB-HYBRID-TOOL-001 mcp-web global tool launches hybrid host

The Nuke publish/deploy path for the mcp-web global dotnet tool must package the Blazor Hybrid host while preserving the installed command name mcp-web.
Scope: layer-1+
**Acceptance Criteria:**
- [x] The web UI global tool package is produced from McpServerManager.Web.Hybrid rather than McpServerManager.Web. (evidence: build/Build.BuildAndDeployTargets.cs:759-761; dotnet build build/Build.csproj --no-restore; build.ps1 UpdateWebUiTool --what-if --skip-version-bump; git diff --check.)
- [x] The installed command remains mcp-web. (evidence: build/Build.BuildAndDeployTargets.cs:759-761; dotnet build build/Build.csproj --no-restore; build.ps1 UpdateWebUiTool --what-if --skip-version-bump; git diff --check.)

## FR-WEB-NAV-001 Persistent web navigation and workspace controls

MCP Web and the Hybrid host must provide a persistent back button, a Ctrl+W workspace picker matching Director behavior, workspace-change reload semantics for cached page state, and a TODO sidebar that defaults to open TODOs with Show Done off.
Scope: layer-1+

