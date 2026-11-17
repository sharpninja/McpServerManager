# mcp-web C4 architecture

Status: planning only. The implementation plan is not approved.

## Purpose

This architecture package reverse engineers the current mcp-web runtime and records the proposed Requirements Management definitions in Structurizr data only. It does not add product or test code.

The model is at [structurizr/workspace.dsl](structurizr/workspace.dsl).

## Diagrams of new and changed C4 elements

These review diagrams are intentionally scoped to elements or relationships introduced or changed by the Requirements Management plan. Existing elements appear only when they provide required architectural context. The Structurizr DSL remains the authoritative architecture model; the diagrams are reproducible Graphviz projections with tracked `.dot` sources.

Color and line conventions:

- blue and dark gray: unchanged current context;
- orange: an existing element changed or constrained by the plan;
- yellow with a dashed border: a new or proposed element or relationship;
- red with a dashed border: a required capability that does not exist yet.

### System context changes

New requirements roles, the changed management-client boundary, QuadBrain identifier generation, and the missing authoritative audit-query capability.

[Open SVG](diagrams/01-system-context-changes.svg) · [Graphviz source](diagrams/01-system-context-changes.dot)

![C4 system context changes](diagrams/01-system-context-changes.svg)

### Container changes

The Web, UI.Core, and Director containers affected by the plan, plus the QBrain and QuadBrain containers they consume.

[Open SVG](diagrams/02-container-changes.svg) · [Graphviz source](diagrams/02-container-changes.dot)

![C4 container changes](diagrams/02-container-changes.svg)

### Shared Web Runtime component changes

The new Requirements shell, thin pages, host adapters, and QuadBrain identifier adapter, together with the changed shell and composition root.

[Open SVG](diagrams/03-web-components-changes.svg) · [Graphviz source](diagrams/03-web-components-changes.dot)

![C4 Shared Web Runtime component changes](diagrams/03-web-components-changes.svg)

### Shared UI.Core component changes

The target domain contracts, CQRS messages and handlers, service ports, reusable ViewModels, operation state, and migration from the current lossy requirements contracts.

[Open SVG](diagrams/04-ui-core-components-changes.svg) · [Graphviz source](diagrams/04-ui-core-components-changes.dot)

![C4 Shared UI.Core component changes](diagrams/04-ui-core-components-changes.svg)

### QBrain and QuadBrain dependencies

The broader use of existing QBrain capabilities, the new QuadBrain dependency, and the proposed QBrain audit-query gap.

[Open SVG](diagrams/05-qbrain-quadbrain-changes.svg) · [Graphviz source](diagrams/05-qbrain-quadbrain-changes.dot)

![C4 QBrain and QuadBrain dependency changes](diagrams/05-qbrain-quadbrain-changes.svg)

### Director compatibility boundary

The existing Director adapter and composition root, the current compatibility port, the proposed interface-segregated ports, and the unresolved migration-timing decision.

[Open SVG](diagrams/06-director-compatibility-changes.svg) · [Graphviz source](diagrams/06-director-compatibility-changes.dot)

![C4 Director compatibility changes](diagrams/06-director-compatibility-changes.svg)

### Use-case dynamic summary

The seven planned requirements workflows from actor and view state through UI.Core boundaries to QBrain or QuadBrain.

[Open SVG](diagrams/07-use-case-dynamics.svg) · [Graphviz source](diagrams/07-use-case-dynamics.dot)

![C4 Requirements Management dynamic summary](diagrams/07-use-case-dynamics.svg)

## Scope represented

The model includes:

- the portable `mcp-web` .NET tool launcher;
- the Linux x64 ASP.NET Core Web payload;
- the Windows x64 MAUI Blazor Hybrid payload;
- the shared Web runtime and Primer-style Razor shell;
- the shared UI.Core CQRS, service-port, handler, and ViewModel boundaries;
- Director as an existing UI.Core consumer and compatibility constraint;
- QBrain requirements, workspace, use-case, diagram, recovery, document, and persistence boundaries;
- QuadBrain identifier generation through `POST /v1/chat/completions`;
- OIDC identity and active-workspace propagation;
- NuGet distribution and platform-specific deployment;
- the proposed Requirements Management interfaces, domain records, CQRS messages, handlers, ViewModels, Web adapters, and operational-state definitions;
- dynamic views for use cases 10230 through 10236;
- traceability to FR-WEB-004 through FR-WEB-015.

## Current-state observations

The following are observations from the repository and live QBrain contracts:

- `McpServerManager.Web.Tool` is the generic launcher. It selects the Windows Hybrid executable or Linux Web executable and forwards arguments without shell parsing.
- `McpServerManager.Web.Hybrid` references `McpServerManager.Web`, calls `AddWebServices`, and renders the shared routes through a local BlazorWebView.
- `McpServerManager.Web` is both the Linux ASP.NET Core host and the assembly containing shared Razor components, Web service registration, adapters, and `WebMcpContext`.
- `WebMcpContext` owns control and active-workspace clients and synchronizes bearer/API-key authentication with the selected workspace.
- `McpServerManager.UI.Core` is the host-agnostic shared library for CQRS contracts, handlers, API abstractions, state, and reusable ViewModels.
- the existing requirements slice in UI.Core and Director is intentionally shown as `CurrentLimited`. Its DTOs retain only basic FR/TR/TEST/mapping fields and cannot support the approved subsystem without expansion.
- the existing Director requirements adapter performs real basic CRUD/mapping/generation calls, but its workspace-assignment methods currently return simulated success.
- QBrain already exposes the native requirements, acceptance criteria, mappings, layers/effective resolution, recovery, documents, use cases, diagram graph, lifecycle, product, and coverage behavior needed by FR-WEB-004 through FR-WEB-013 and most of FR-WEB-015.
- the workspace current requirement layer is owned by the QBrain workspace service, while layer catalog/effective resolution is owned by the requirements service.
- QBrain does not currently expose the durable cross-operation requirements audit query required by FR-WEB-014.
- QuadBrain identifier creation is an existing chat-completions dependency, not a proposed requirement-ID endpoint.

## Target separation rules

The target model applies the repository's cross-platform methodology:

- UI shells own rendering, input wiring, focus, dialogs, navigation, and other view-only behavior.
- reusable ViewModels own bindable state, UI validation, filters, drafts, selection, and command/query dispatch. They do not perform network, filesystem, process, parsing, or composition work.
- CQRS messages carry primitives and transport-neutral DTOs only. They never carry ViewModel, HTTP, Razor, MAUI, or Terminal.Gui objects.
- handlers own application behavior, authorization, validation sequencing, refresh/invalidation outcomes, and typed failure mapping.
- interface-segregated UI.Core service ports define host-independent operations.
- Web and Director adapters implement those ports and own typed-client calls, active-workspace propagation, authentication forwarding, and transport mapping.
- QBrain remains the source of truth. Browser or ViewModel state is never treated as authoritative requirements or audit data.
- runtime workspace values are resolved from `WorkspaceContextViewModel` and readiness gates rather than pushed imperatively into services.
- the existing `IRequirementsApiClient` remains as a compatibility boundary until consumers migrate. New behavior must not be implemented twice behind the old and new ports.

## Proposed code definitions recorded in C4 data

The Structurizr properties record the proposed names, not implementations.

### Domain contracts

- `RequirementKind`
- `RequirementKey`
- `RequirementSummary`
- `FunctionalRequirement`
- `TechnicalRequirement`
- `TestingRequirement`
- `AcceptanceCriterion`
- `RequirementMapping`
- `RequirementLayer`
- `RequirementScope`
- `EffectiveRequirementSet`
- `WorkspaceCurrentRequirementLayer`
- `RequirementRecoveryPayload`
- `RequirementRecoveryPlan`
- `RequirementRecoveryAction`
- `RequirementRecoveryRun`
- `RequirementDocumentInput`
- `RequirementIngestResult`
- `GeneratedRequirementDocument`
- `UseCaseSummary`
- `UseCaseAggregate`
- `UseCaseActor`
- `UseCaseFlow`
- `UseCaseStep`
- `UseCaseFrLink`
- `UseCaseCoverage`
- `UseCaseDiagramGraph`
- `UseCaseDiagram`
- `RequirementAuditEvent`
- `RequirementAuditFilter`
- `RequirementAuditPage`
- `RequirementOperationError`
- `ValidationIssue`
- `ConflictDetail`
- `PermissionDetail`
- `StaleDataState`

### Service ports

- `IRequirementCatalogApiClient`
- `IRequirementTraceabilityApiClient`
- `IRequirementLayerApiClient`
- `IRequirementRecoveryApiClient`
- `IRequirementDocumentApiClient`
- `IUseCaseApiClient`
- `IRequirementAuditApiClient`
- `IRequirementIdentifierGenerator`

### Reusable ViewModels

- `RequirementsShellViewModel`
- `RequirementsOverviewViewModel`
- `RequirementCatalogViewModel`
- `RequirementEditorViewModel`
- `RequirementTraceabilityViewModel`
- `RequirementLayersViewModel`
- `RequirementLayerEditorViewModel`
- `RequirementRecoveryViewModel`
- `RequirementDocumentsViewModel`
- `UseCaseCatalogViewModel`
- `UseCaseEditorViewModel`
- `UseCaseDiagramViewModel`
- `RequirementAuditViewModel`

### Web adapters

- `RequirementCatalogApiClientAdapter`
- `RequirementTraceabilityApiClientAdapter`
- `RequirementLayerApiClientAdapter`
- `RequirementRecoveryApiClientAdapter`
- `RequirementDocumentApiClientAdapter`
- `UseCaseApiClientAdapter`
- `RequirementAuditApiClientAdapter`
- `QuadBrainRequirementIdentifierGenerator`

The complete command and query names are recorded on the `Target Requirements CQRS Messages` component in the DSL.

## Requirement and use-case trace

The implementation handoff is governed by the [Byrd Development Process v4 plan](IMPLEMENTATION-PLAN-BDPV4.md) and durable TODO `PLAN-WEBREQS-001`. The plan defines phase state transitions, named RED tests, success-mock validation, real GREEN and refactor criteria, per-phase coverage, cumulative zero-fail/zero-skip gates, commands owned by a secondary Requirements-specific NUKE project, rollback, and independent hostile validation. The repository's existing NUKE project remains unchanged and retains packaging/deployment ownership. Product and test implementation remains unauthorized while that plan is `Draft`.

The QBrain workspace now maps every functional requirement below to its capability-specific technical requirement, the cross-cutting architecture, operational-state, and Byrd-quality technical requirements, and its capability-specific and cross-cutting test requirements. The canonical mapping is recorded in the implementation plan; Markdown remains a projection rather than the requirements source of truth.

- FR-WEB-004: Requirements shell, overview, workspace scope, and subsystem navigation.
- FR-WEB-005: Catalog, native lifecycle fields, CRUD, batch behavior, and deletion.
- FR-WEB-006: QuadBrain-assisted identifier candidate creation and collision validation.
- FR-WEB-007: Structured acceptance criteria.
- FR-WEB-008: Traceability, coverage, and supported gap repair.
- FR-WEB-009: Layer catalog, current layer, scope, and effective result.
- FR-WEB-010: Exceptional recovery planning, atomic apply, replay, conflict, and lookup.
- FR-WEB-011: Confirmed direct ingest plus document generation/download.
- FR-WEB-012: Use-case aggregate, Realizes, approval, product, and coverage.
- FR-WEB-013: Persisted graph authoring and generated use-case/sequence diagrams.
- FR-WEB-014: Authoritative durable audit query dependency and unavailable state.
- FR-WEB-015: Authorization, accessibility, and recoverable operational states.
- UC 10230: Author and maintain a requirement.
- UC 10231: Analyze and repair requirements coverage.
- UC 10232: Manage requirement layers and inspect the effective set.
- UC 10233: Recover requirements after an exceptional store failure.
- UC 10234: Ingest and generate requirements documents.
- UC 10235: Manage use cases and diagrams.
- UC 10236: Review requirements audit and operational health.

## Architecture decisions already locked by approved requirements and UI

- blank IDs use QuadBrain chat completions, then Web validates grammar and checks QBrain for collision before normal create;
- the generated ID remains editable and visible for confirmation;
- recovery is exceptional repair, never routine editing;
- recovery dry-run and apply reuse the same idempotency key and payload hash;
- recovery does not imply support for mappings, deletion, notes, criteria, or scope fields absent from the QBrain recovery contract;
- document ingest currently applies directly and therefore requires explicit confirmation;
- current-layer selection uses the QBrain workspace surface, while layer/effective operations use the QBrain requirements surface;
- the audit page must show authoritative-unavailable until QBrain exposes the required durable query;
- Web and Hybrid reuse the same pages, adapters, CQRS, and ViewModels;
- Director remains a compatibility consumer of UI.Core and must not gain a dependency on Web.

## Design decisions still requiring operator review

These are not implementation blockers for the C4 model, but they must be resolved before the implementation plan can be approved:

- whether the first implementation slice migrates Director from the current monolithic `IRequirementsApiClient` to the new interface-segregated ports or preserves Director on the compatibility interface until Web is complete;
- the final QBrain audit endpoint path, pagination model, retention, authorization policy, and before/after payload-redaction rules;
- whether generated requirement documents are returned as buffered content, streamed content, or server-side export metadata for each supported format;
- the precise optimistic-concurrency token used by requirement, use-case, layer, and diagram updates;
- the supported batch limits and whether mixed-kind batch failures return one aggregate problem or per-record validation details;
- whether use-case diagram stale detection compares use-case version, diagram version, an ETag, or a server-generated concurrency token;
- whether Web identifier collision checking uses a dedicated existence query or a normal kind-specific get operation.

## Validation expectations

Before architecture approval:

- select and pin a Structurizr CLI version, because the repository does not currently declare one;
- validate the Structurizr DSL with that pinned version;
- render and inspect the system-context, container, Web component, UI.Core component, Director component, seven dynamic, and two deployment views;
- verify every proposed element is tagged `Proposed` and every unavailable server dependency is tagged `Gap`;
- reconcile all element properties against FR-WEB-004 through FR-WEB-015 and use cases 10230 through 10236;
- run the repository architecture checks after any future code implementation, not during this planning-only change.

Static checks completed on 2026-11-16:

- the DSL has balanced braces;
- all twelve FR identifiers and all seven use-case identifiers are explicitly present;
- the model contains seven dynamic views, two deployment environments, and two deployment views;
- deployment environments are declared under `model`, while deployment views are declared under `views`;
- all seven tracked Graphviz sources render successfully to SVG, and the rendered diagrams were visually inspected;
- `git diff --check` passes.

Structurizr parser validation and Structurizr-native rendering remain pending. No Structurizr CLI or repository-pinned version is present, and the available Docker client has no running Linux engine. The Graphviz change diagrams do not substitute for that validation.
