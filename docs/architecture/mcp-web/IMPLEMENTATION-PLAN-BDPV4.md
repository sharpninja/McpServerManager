# Web Requirements Management — Byrd Development Process v4 Plan

- Status: Draft — planning only
- Execution TODO: `PLAN-WEBREQS-001`
- Implementation authorization: Not granted
- Architecture baseline: `docs/architecture/mcp-web/README.md` and `docs/architecture/mcp-web/structurizr/workspace.dsl`
- Approved UI baseline: `docs/wireframes/web-ui/requirements/_manifest.md`
- Canonical functional requirements: `FR-WEB-004` through `FR-WEB-015`
- Canonical use cases: `10230` through `10236`

## 1. V² outcome

### Viable

McpServer Web provides a complete workspace-scoped Requirements Management subsystem that uses QBrain as the source of truth, QuadBrain chat completions for blank-ID candidate creation, UI.Core CQRS and reusable ViewModels for shared behavior, Web adapters for transport and authentication, and the same Razor component surface in Web and Windows Hybrid. Director remains separated from Web and consumes UI.Core through an approved compatibility or migrated adapter boundary.

### Valuable

Operators can author, inspect, trace, layer, recover, ingest, generate, and audit requirements and use cases from one coherent interface without browser-owned authority, duplicated host logic, hidden workspace changes, or unsafe recovery behavior. The implementation remains maintainable across Windows and Linux and is demonstrably traceable from FR and AC through TR, TEST, implementation, and independent validation evidence.

## 2. Scope

### In scope

- Requirements shell, overview, navigation, and workspace invalidation.
- FR, TR, and TEST catalog, detail, create, update, atomic batch, and hard delete.
- Raw-text and rendered-Markdown tabs in requirement editing.
- QuadBrain-assisted blank-ID candidate generation followed by local grammar validation, QBrain collision checking, operator confirmation, and normal QBrain creation.
- Structured acceptance criteria, TODO-copy review, completion projection, and evidence.
- FR-to-TR and FR-to-TEST mappings, use-case Realizes coverage, diagram coverage, and supported gap repair.
- Requirement layers, workspace current-layer selection, scope fields, and effective-set inspection.
- Exceptional recovery planning, exact-payload hashing, atomic apply, replay, conflict, and run lookup.
- Requirements document ingest and generation using the formats and result forms QBrain actually exposes.
- Use-case aggregate CRUD, actors, ordered flows and steps, special requirements, extension points, lifecycle, product membership, Realizes links, and coverage.
- Persisted schema-v1 use-case graph editing plus Mermaid, PlantUML, and sequence generation.
- Authoritative audit unavailable behavior now and durable QBrain audit integration only when the required query contract exists.
- Authorization, accessibility, recoverable system states, aiUnit visual validation, Windows Hybrid smoke, Linux Web smoke, local NUKE packaging validation, C4 and traceability reconciliation.

### Out of scope

- A new QBrain requirement-ID endpoint. Blank-ID generation uses the existing QuadBrain chat-completions surface.
- Browser-derived or Web-local audit history as an authoritative substitute.
- Expanding recovery beyond the fields QBrain recovery accepts.
- Replacing QBrain persistence with a Web cache.
- Director-to-Web references.
- Unrelated Desktop, Android, TODO, session-log, or MCP server feature work.
- CI/CD. All quality, packaging, and deployment gates in this plan are local NUKE or explicit operator-run actions.
- Any modification to the repository's existing `build/Build.csproj`, `build/Build.cs`, partial build files, root `build.ps1`, or root `build.sh`. Requirements quality gates belong to a secondary NUKE project.
- NuGet publishing, production deployment, or remote installation without a separate release authorization at execution time.

## 3. Canonical traceability

The QBrain workspace contains these mappings:

- `FR-WEB-004` → `TR-WEB-ARCH-004`, `TR-WEB-SHELL-004`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-004`, `TEST-WEB-015`.
- `FR-WEB-005` → `TR-WEB-ARCH-004`, `TR-WEB-CATALOG-005`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-005`, `TEST-WEB-015`.
- `FR-WEB-006` → `TR-WEB-ARCH-004`, `TR-WEB-ID-006`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-006`, `TEST-WEB-015`.
- `FR-WEB-007` → `TR-WEB-ARCH-004`, `TR-WEB-CRITERIA-007`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-007`, `TEST-WEB-015`.
- `FR-WEB-008` → `TR-WEB-ARCH-004`, `TR-WEB-TRACE-008`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-008`, `TEST-WEB-015`.
- `FR-WEB-009` → `TR-WEB-ARCH-004`, `TR-WEB-LAYER-009`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-009`, `TEST-WEB-015`.
- `FR-WEB-010` → `TR-WEB-ARCH-004`, `TR-WEB-RECOVERY-010`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-010`, `TEST-WEB-015`.
- `FR-WEB-011` → `TR-WEB-ARCH-004`, `TR-WEB-DOCS-011`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-011`, `TEST-WEB-015`.
- `FR-WEB-012` → `TR-WEB-ARCH-004`, `TR-WEB-USECASE-012`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-012`, `TEST-WEB-015`.
- `FR-WEB-013` → `TR-WEB-ARCH-004`, `TR-WEB-DIAGRAM-013`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-013`, `TEST-WEB-015`.
- `FR-WEB-014` → `TR-WEB-ARCH-004`, `TR-WEB-AUDIT-014`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-014`, `TEST-WEB-015`.
- `FR-WEB-015` → `TR-WEB-ARCH-004`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016` → `TEST-WEB-015`.

No phase may enter TestDesign with an unmapped FR or AC in its scope.

## 4. Byrd v4 execution model

Every implementation phase progresses through:

`Draft → Planned → TestDesign → TestReady → Implementing → Validating → Complete`

`Blocked` and `Cancelled` are exceptional states.

The transition rules are:

- Draft → Planned: V², scope, requirements, interfaces, decisions, target projects, risks, rollback, and dependencies are explicit.
- Planned → TestDesign: every scoped FR, TR, TEST, AC, and UC is mapped to named tests.
- TestDesign → TestReady: the named tests exist, compile, and fail for the expected missing-behavior reason.
- TestReady → Implementing: success mocks prove the test model and orchestration assumptions; no production behavior is changed to force RED.
- Implementing → Validating: the real implementation passes the slice tests after refactoring without weakening assertions.
- Validating → Complete: current and all prior unit groups pass with zero failed and zero skipped tests; coverage, configuration, traceability, architecture, integration, documentation, and hostile validation gates pass.

The implementer never self-certifies a phase. A separate hostile validator reruns the declared gate and issues matching Markdown and JSON receipts with `OverallVerdict: AGREE` before the phase task is marked done.

## 5. TDD and coverage policy

Each phase follows this order:

1. Derive acceptance tests from the scoped FR, AC, TR, TEST, UC, approved UI, and current QBrain contract.
2. Add the named tests first and record the expected RED reason.
3. Configure all success-path substitutes and prove the test model reaches the intended boundary. This is the Byrd success-mock validation step.
4. Implement the smallest real behavior that reaches GREEN.
5. Refactor while the focused tests remain green.
6. Run the phase unit group.
7. Run every prior Requirements unit group.
8. Run the full unit suite with zero failed and zero skipped tests.
9. Only then run integration, bUnit, aiUnit, smoke, or package validation in the phase scope.
10. Run configuration, traceability, architecture, and hostile-validation gates.

Coverage requirements:

- Every scoped FR acceptance criterion has at least one executable test or a dependency-blocked test that prevents TestReady.
- Touched handlers, adapters, and ViewModels achieve at least 90% line coverage in every feature phase.
- Contract and mapper cases cover 100% of supported requirement kinds, result variants, and typed failure variants in the phase.
- Accessibility and approved-wireframe coverage is scenario-based: every affected route, dialog, system state, and approved asset is exercised.
- No declared gate permits failed or skipped tests. Deferred work remains in the TODO and is not represented by skipped tests.

## 6. Secondary NUKE quality-gate project contract

Phase 0 creates a separate NUKE project at `build-requirements/Requirements.Build.csproj`, with its build class and helpers contained beneath `build-requirements/`. It also creates independent repository-root launchers named `requirements-build.ps1` and `requirements-build.sh`.

The secondary project owns the `TestGroups`, `RequirementsCoverage`, `Test`, `ValidateConfig`, `ValidateTraceability`, and `ValidateArchitecture` targets and the `TestGroup` and `MinimumLineCoverage` parameters. It may invoke the solution, test projects, coverage collector, Structurizr CLI, and read-only requirement projections as inputs. It must not reference, import, compile, patch, or extend `build/Build.csproj`, `build/Build.cs`, its partial classes, root `build.ps1`, or root `build.sh`.

After Phase 0, every feature phase uses these exact commands from the repository root:

```powershell
pwsh -File ./requirements-build.ps1 TestGroups --TestGroup Requirements.P<n>.<Name> --Configuration Release
pwsh -File ./requirements-build.ps1 RequirementsCoverage --TestGroup Requirements.P<n>.<Name> --MinimumLineCoverage 90 --Configuration Release
pwsh -File ./requirements-build.ps1 Test --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateConfig --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateTraceability --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateArchitecture --Configuration Release
```

Linux uses the same targets through `./requirements-build.sh`.

`TestGroups` runs the selected group plus all prior Requirements groups. `Test` runs the repository's complete unit scope. `RequirementsCoverage` fails when a touched handler, adapter, or ViewModel falls below the threshold. `ValidateTraceability` fails for unmapped FR/TR/TEST/AC/UC evidence. `ValidateArchitecture` enforces CQRS, host-neutral UI.Core, presentation-only Razor, no Director-to-Web dependency, and no duplicated host workflow.

The repository's existing NUKE project remains the unchanged packaging and deployment authority. Phase 12 may call its already-existing targets for package validation, but this feature plan adds no target, parameter, dependency, source file, or behavior to that project.

## 7. Decision register

Phase 0 cannot exit until each item is recorded as an operator-approved PlanningDecision or an external dependency with an explicit blocked behavior.

- D01 — Structurizr CLI version and reproducible local invocation.
- D02 — Director disposition: preserve the monolithic compatibility adapter until Web completion, or migrate Director to the segregated ports in Phase 1.
- D03 — QBrain audit query path, paging, retention, authorization, correlation, and before/after redaction. Until supplied, only authoritative-unavailable behavior is implementable.
- D04 — Requirement document delivery. The proposed default is response-native behavior: buffered content where QBrain returns content and server-side export metadata where QBrain returns metadata.
- D05 — Opaque concurrency token for requirement, layer, use-case, graph, and diagram updates.
- D06 — Batch limits and validation shape. The proposed default is no invented browser limit; QBrain remains authoritative and per-record details are retained when returned.
- D07 — Diagram stale token. It must be server-authored; the client must not infer authoritative freshness from browser timestamps.
- D08 — Identifier collision query. The proposed default is the normal kind-specific QBrain get operation unless QBrain exposes a dedicated existence query.
- D09 — Hostile-validator runtime identity and receipt command available in this workspace. The role is functionally separate even if the implementation agent changes.

## 8. Phase charters

### Phase 0 — Governance, quality-gate bootstrap, and baseline

- State: Draft
- TODO task: Phase 0
- Trace: `TR-WEB-ARCH-004`, `TR-WEB-QUALITY-016`, `TEST-WEB-015`

V²: Make every later slice mechanically enforce Byrd v4 locally before feature code begins.

Entry:

- Operator approves this plan for Phase 0 only.
- Existing dirty worktree is inventoried and unrelated user changes remain untouched.

Deliverables:

- Create `build-requirements/Requirements.Build.csproj` as a secondary NUKE project with an isolated build class and helper sources.
- Create independent `requirements-build.ps1` and `requirements-build.sh` launchers that execute only the secondary project.
- Add secondary-project `TestGroups`, `RequirementsCoverage`, `Test`, `ValidateConfig`, `ValidateTraceability`, and `ValidateArchitecture` targets without modifying the existing repository NUKE project or its launchers.
- Add deterministic test-group traits and group-to-project filters.
- Pin and validate a Structurizr CLI version.
- Capture baseline build, test counts, existing skips, coverage, warnings, C4 validation, and current package build behavior.
- Resolve D01 through D09 or mark the dependent phase Blocked.
- Record the PlanningDecision entries in the session log and TODO.

First RED tests:

- `tests/McpServerManager.Web.Tests/Architecture/RequirementsBuildGateTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsTraceabilityGateTests.cs`

Expected RED: the secondary NUKE project, independent launchers, required targets, parameters, trace rules, architecture checks, and isolation assertions are absent.

Success-mock validation: invoke the secondary target contract against a fake test runner and fake trace inventory; prove target selection, non-zero failure propagation, zero-skip enforcement, coverage threshold behavior, and that no path loads or modifies the existing repository NUKE project.

GREEN and refactor: implement the isolated project, launchers, targets, and shared gate helpers without changing application behavior or any existing NUKE source; remove duplicate command construction inside the secondary project only.

Coverage: 100% of the gate contract cases and failure branches; line coverage is not used for declarative NUKE glue. The full existing unit scope must still have zero failures. Existing skipped tests are baseline defects to resolve or exclude from the declared unit scope by an approved PlanningDecision; they may not be silently accepted.

Exit:

- All local gate commands exist and return deterministic pass/fail status.
- Isolation tests prove the secondary project does not reference or modify the repository NUKE project and that the existing build files are byte-for-byte unchanged by the phase.
- Structurizr validates with the pinned version.
- Baseline evidence and every PlanningDecision are recorded.
- No feature phase remains Planned if one of its required decisions is open.
- Hostile validator agrees with the gate bootstrap.

Rollback: remove only `build-requirements/`, `requirements-build.ps1`, `requirements-build.sh`, and their tests; the existing NUKE project requires no restoration because it is never changed.

### Phase 1 — Host-neutral contracts, ports, CQRS, reusable state, and compatibility

- State: Draft
- TODO task: Phase 1
- Trace: all FRs; `TR-WEB-ARCH-004`, `TR-WEB-QUALITY-016`; all TEST-WEB-004…015
- Use cases: 10230…10236

V²: Establish one testable shared model and orchestration boundary before any page implements behavior.

Deliverables:

- UI.Core domain records for requirement kinds, keys, summaries, native detail, criteria, mappings, layers/effective results, recovery, documents, use cases, graphs/diagrams, audit, paging, typed failures, concurrency, and operation results.
- Interface-segregated cancellation-aware ports for catalog, traceability, layers, recovery, documents, use cases, audit, and identifier generation.
- CQRS commands and queries grouped by capability; messages contain primitives and host-neutral domain DTOs only.
- Handlers for authorization, sequencing, typed failure translation, and deterministic refresh outcomes.
- Reusable state and ViewModel foundations with no network, filesystem, process, or service-construction work.
- One compatibility boundary for existing `RequirementsMessages.cs`, `IRequirementsApiClient`, existing requirement ViewModels, and Director adapter according to D02.
- Scoped DI registration contract shared by Web and Hybrid.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementContractRoundTripTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsMessageShapeTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsHandlerSuccessTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsViewModelDispatchTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsBoundaryTests.cs`
- `tests/McpServerManager.Director.Tests/RequirementsCompatibilityTests.cs`

Expected RED: missing records, ports, messages, handlers, ViewModels, registration, and lossless compatibility mapping.

Success-mock validation: successful substitutes return every native result variant; handlers make the expected call once, make no unrelated calls, preserve workspace-independent data, and return deterministic refresh scopes.

GREEN and refactor: add the smallest contracts and orchestration needed by later phases; centralize mapping and typed failures; keep page/rendering types out of UI.Core.

Coverage: 100% supported kind/result/failure contract cases; at least 90% line coverage on touched handlers and ViewModels.

Gate: `Requirements.P1.Foundation` plus all Phase 0 gates.

Exit:

- UI.Core is host-neutral and interface-segregated.
- Web and Hybrid can resolve the same scoped graph.
- Director boundary follows D02 and contains no simulated-success workspace assignment.
- Architecture and traceability gates pass.
- Hostile validator agrees.

Rollback: additive contracts remain behind unused registrations; compatibility adapter restores previous callers without Director referencing Web.

### Phase 2 — Requirements shell, overview, workspace scope, and operational states

- State: Draft
- TODO task: Phase 2
- Trace: `FR-WEB-004`, `FR-WEB-015`; `TR-WEB-SHELL-004`, `TR-WEB-OPS-015`; `TEST-WEB-004`, `TEST-WEB-015`
- Use case: 10236 operational-health portion

V²: Give users a trustworthy entry point that always shows which workspace and authority they are viewing.

Deliverables:

- Requirements navigation entry and route hierarchy.
- Shared shell, overview, toolbar, filters, notices, retry controls, and state presenters.
- QBrain-derived health and coverage summaries only.
- Workspace-change invalidation through `WorkspaceContextViewModel.ChangeVersion`.
- Permission-aware actions, focus management, status announcements, and route/query preservation.
- Approved assets 00, 01, and 11.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsShellViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsShellComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsOverviewComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsOperationalStateTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsWorkspaceSwitchTests.cs`

Expected RED: routes, shell state, overview projection, invalidation, and accessible state presenters are absent.

Success-mock validation: successful overview and permission substitutes produce the approved state; workspace switch proves the old snapshot is never presented as current.

GREEN and refactor: implement shared components and ViewModel projections; move no business rules into Razor.

Coverage: every AC on FR-WEB-004 and the Phase 2 subset of FR-WEB-015; at least 90% line coverage on touched handlers and ViewModels; 100% shell state variants.

Gate: `Requirements.P2.Shell`, then P0–P2, full unit, bUnit, traceability, architecture, and hostile validation.

Rollback: remove route/nav registration and shared shell components; no server state changes.

### Phase 3 — Catalog, editor, Markdown, acceptance criteria, CRUD, batch, delete, and blank ID

- State: Draft
- TODO task: Phase 3
- Trace: `FR-WEB-005`, `FR-WEB-006`, `FR-WEB-007`, `FR-WEB-015`; corresponding TRs and `TEST-WEB-005`, `TEST-WEB-006`, `TEST-WEB-007`, `TEST-WEB-015`
- Use case: 10230

V²: Let authorized users safely maintain native requirement records without losing drafts, fields, criteria, or workspace authority.

Deliverables:

- Catalog filter, paging, selection, and supported batch behavior.
- FR, TR, and TEST detail/edit forms with native fields and layer scope.
- Accessible Raw and Rendered Markdown tabs using safe rendering with embedded HTML disabled.
- Structured criteria add, edit, order, satisfied state, evidence, remove, and TODO-copy review.
- Create, update, delete confirmation, typed validation/conflict/permission failures, and draft preservation.
- Blank-ID flow through QuadBrain chat completions; exact-one-candidate parsing; kind grammar; D08 collision query; editable confirmation; normal QBrain create.
- Approved assets 02 and 03.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementCatalogHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementEditorViewModelTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/AcceptanceCriteriaHandlerTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/QuadBrainIdentifierGeneratorTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementEditorComponentTests.cs`

Expected RED: native detail round-trip, Markdown tabs, criteria operations, mutation sequencing, and identifier workflow are absent.

Success-mock validation: all success substitutes return realistic native records; generated-ID tests prove create is not called before confirmation and no mutation occurs on generation, grammar, collision, or permission failure.

GREEN and refactor: implement one end-to-end create/read/update/delete path first, then batch and criteria; reuse existing safe Markdown rendering rather than duplicate it.

Coverage: 100% FR/TR/TEST field, criteria operation, and typed failure variants; every AC on FR-WEB-005…007; at least 90% line coverage on touched handlers, adapters, and ViewModels.

Gate: `Requirements.P3.Catalog`, then P0–P3, full unit, bUnit, QBrain/QuadBrain contract tests, traceability, architecture, and hostile validation.

Rollback: feature routes/actions can be disabled while preserving the shell; no client-side migration; QBrain remains authoritative.

### Phase 4 — Traceability, coverage, and supported gap repair

- State: Draft
- TODO task: Phase 4
- Trace: `FR-WEB-008`, `FR-WEB-015`; `TR-WEB-TRACE-008`, `TR-WEB-OPS-015`; `TEST-WEB-008`, `TEST-WEB-015`
- Use case: 10231

V²: Make missing coverage actionable while distinguishing supported repair from unsupported server behavior.

Deliverables:

- Matrix joins FR-to-TR, FR-to-TEST, criteria completion, Realizes links, and diagram state.
- All approved filters with stable navigation context.
- Supported mapping and Realizes repairs only.
- Partial-failure projection and authoritative refresh.
- Approved asset 04.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityQueryHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementTraceabilityApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsTraceabilityComponentTests.cs`

Expected RED: joined projection, filters, repairs, and refresh scopes are absent.

Success-mock validation: independent success substitutes prove the join and refresh logic without browser authority; partial success remains explicitly partial.

GREEN and refactor: implement read projection before repair commands; centralize coverage computation from authoritative DTOs.

Coverage: every matrix column, filter, gap class, repair outcome, and AC; at least 90% line coverage on touched handlers, adapters, and ViewModels.

Gate: `Requirements.P4.Traceability`, then P0–P4 and standard gates.

Rollback: disable repair actions while retaining read-only matrix; no data backfill.

### Phase 5 — Layers, current-layer selection, and effective requirements

- State: Draft
- TODO task: Phase 5
- Trace: `FR-WEB-009`, `FR-WEB-015`; `TR-WEB-LAYER-009`, `TR-WEB-OPS-015`; `TEST-WEB-009`, `TEST-WEB-015`
- Use case: 10232

V²: Let users understand which requirements apply without confusing layer catalog ownership with workspace selection.

Deliverables:

- Layer list/create/update with immutable key and order after create.
- Scope-start and optional scope-end validation.
- Workspace API current-layer selection and Requirements API effective resolution.
- Concurrency behavior from D05.
- Approved assets 05 and 06.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerComponentTests.cs`

Expected RED: split service ownership, immutability, effective projection, and concurrency handling are absent.

Success-mock validation: Workspace and Requirements substitutes prove each call goes to the correct owner and no duplicate mutation occurs.

GREEN and refactor: implement read/effective flow, then create/update/current selection; share layer selectors with the editor.

Coverage: every layer result, scope validation, ownership path, conflict, and AC; at least 90% line coverage on touched code.

Gate: `Requirements.P5.Layers`, then P0–P5 and standard gates.

Rollback: retain read-only effective view; disable mutation routes; no layer migration.

### Phase 6 — Exceptional recovery

- State: Draft
- TODO task: Phase 6
- Trace: `FR-WEB-010`, `FR-WEB-015`; `TR-WEB-RECOVERY-010`, `TR-WEB-OPS-015`; `TEST-WEB-010`, `TEST-WEB-015`
- Use case: 10233

V²: Permit bounded repair after store failures without turning recovery into a second editor or weakening idempotency.

Deliverables:

- Recovery payload editor limited to supported FR/TR/TEST fields.
- Exact payload hash and idempotency-key retention.
- Dry-run plan, explicit confirmation, atomic apply, replay, conflict, and run lookup.
- Copy that excludes unsupported mappings, deletion, notes, criteria, and scope.
- Approved assets 07 and 08.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHashTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryComponentTests.cs`

Expected RED: payload identity, sequencing, replay/conflict, and bounded field model are absent.

Success-mock validation: dry run and apply success substitutes receive byte-for-byte equivalent normalized payload content, identical hash, and identical key; failure tests prove apply cannot bypass review.

GREEN and refactor: implement plan and run lookup first, then confirmed apply; keep hashing deterministic and centralized.

Coverage: 100% supported field, action, replay, conflict, validation, and atomic-outcome variants; every AC; at least 90% line coverage.

Gate: `Requirements.P6.Recovery`, then P0–P6 and standard gates.

Rollback: disable apply while retaining plan and lookup; QBrain idempotency prevents duplicate accepted writes.

### Phase 7 — Requirements document ingest and generation

- State: Draft
- TODO task: Phase 7
- Trace: `FR-WEB-011`, `FR-WEB-015`; `TR-WEB-DOCS-011`, `TR-WEB-OPS-015`; `TEST-WEB-011`, `TEST-WEB-015`
- Use case: 10234

V²: Move requirements documents into and out of QBrain without hiding direct-apply semantics or crossing workspace boundaries.

Deliverables:

- Markdown and wiki ingest with explicit direct-apply confirmation.
- Created, updated, deleted, skipped, and error projection.
- Functional, technical, testing, mapping, matrix, and all generation selectors.
- D04 response-native download/export handling.
- Approved asset 09.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentWorkspaceIsolationTests.cs`

Expected RED: confirmation, result projection, selectors, transfer behavior, and isolation are absent.

Success-mock validation: each format and result form succeeds through the correct workspace client; no unsupported preview is asserted as authoritative.

GREEN and refactor: implement generation/download before direct-apply ingest; centralize format and result mapping.

Coverage: 100% supported selector, format, result category, transfer variant, permission, and failure paths; every AC; at least 90% line coverage.

Gate: `Requirements.P7.Documents`, then P0–P7 and standard gates.

Rollback: disable ingest while retaining generation; no local document store.

### Phase 8 — Use-case aggregates, lifecycle, products, Realizes, and coverage

- State: Draft
- TODO task: Phase 8
- Trace: `FR-WEB-012`, `FR-WEB-015`; `TR-WEB-USECASE-012`, `TR-WEB-OPS-015`; `TEST-WEB-012`, `TEST-WEB-015`
- Use case: 10235

V²: Manage behavioral requirements as first-class aggregates and connect them to functional requirements without duplicating workflow logic.

Deliverables:

- Catalog and aggregate CRUD.
- Actors, preconditions, postconditions, ordered flows and steps, special requirements, extension points.
- Approval lifecycle, product membership, Realizes links, and QBrain coverage.
- Approved assets 12 and 13.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseAggregateContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseCatalogComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseEditorComponentTests.cs`

Expected RED: aggregate mapping, ordering, lifecycle, product, Realizes, and coverage behavior are absent.

Success-mock validation: complete successful aggregates round-trip without reordered steps or lost fields; lifecycle and Realizes calls remain distinct and refresh authoritative coverage.

GREEN and refactor: implement read/catalog, then edit, then lifecycle/product/Realizes commands.

Coverage: 100% aggregate element, ordering, lifecycle, product, Realizes, conflict, and permission variants; every AC; at least 90% line coverage.

Gate: `Requirements.P8.UseCases`, then P0–P8 and standard gates.

Rollback: preserve read-only catalog/detail while disabling mutation commands; no data migration.

### Phase 9 — Persisted graph authoring and generated diagrams

- State: Draft
- TODO task: Phase 9
- Trace: `FR-WEB-013`, `FR-WEB-015`; `TR-WEB-DIAGRAM-013`, `TR-WEB-OPS-015`; `TEST-WEB-013`, `TEST-WEB-015`
- Use case: 10235

V²: Keep diagram source authoritative and editable while preserving the last valid rendering when graph or aggregate state is invalid or stale.

Deliverables:

- Schema-v1 graph round trip with system boundary, actor nodes, use-case nodes, positions, and supported edges.
- Add, move, edit, connect, remove, validation, unsaved protection, and D07 stale behavior.
- Mermaid and PlantUML from persisted graph; sequence views from current flows and steps.
- Approved asset 14.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseGraphContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramComponentTests.cs`

Expected RED: graph round trip, editor operations, source separation, stale protection, and last-valid rendering are absent.

Success-mock validation: graph-save and generation substitutes prove the correct source is used; invalid/stale responses never replace the last valid diagram.

GREEN and refactor: implement read/render, then edit/save, then stale and failure recovery.

Coverage: 100% supported node/edge/edit/generation/stale/failure variants; every AC; at least 90% line coverage.

Gate: `Requirements.P9.Diagrams`, then P0–P9 and standard gates.

Rollback: revert to read-only generated diagrams; persisted QBrain graph remains intact.

### Phase 10 — Audit dependency and authoritative unavailable behavior

- State: Draft
- TODO task: Phase 10
- Trace: `FR-WEB-014`, `FR-WEB-015`; `TR-WEB-AUDIT-014`, `TR-WEB-OPS-015`; `TEST-WEB-014`, `TEST-WEB-015`
- Use case: 10236

V²: Be honest about accountability: show durable QBrain history when it exists and a clear unavailable state when it does not.

Deliverables:

- Host-neutral audit query/result/filter/page contracts.
- Authoritative-unavailable adapter and UI while D03 is unresolved.
- When D03 is resolved, durable query adapter, filters, paging, details, redaction, authorization, recovery correlation, and ordinary mutation correlation.
- No browser-derived fallback.
- Approved asset 10.

First RED tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementAuditUnavailableComponentTests.cs`
- Deferred-but-not-skipped integration tests are created only when D03 exists; until then they remain a blocked TODO and are not part of a declared executable gate.

Expected RED: audit contracts and explicit authoritative-unavailable behavior are absent.

Success-mock validation: unavailable result produces the approved state and no local event synthesis. After D03, successful authoritative pages preserve server redaction and correlations.

GREEN and refactor: implement unavailable behavior first. Implement the live adapter only after the server contract is approved.

Coverage: 100% unavailable, permission, redaction, paging, filter, and detail variants that exist in the approved contract; every currently implementable AC; at least 90% line coverage on touched code.

Gate: `Requirements.P10.Audit`, then P0–P10 and standard gates.

Exit distinction:

- FR-WEB-014 may be satisfied for the current server state by AC-WEB-014-04 and the authoritative-unavailable UI.
- The live-audit sub-slice remains Blocked, not skipped or falsely complete, until D03 is supplied.

Rollback: remove live adapter registration and return to explicit authoritative-unavailable.

### Phase 11 — Director disposition, cross-host integration, visual/accessibility validation, and smoke

- State: Draft
- TODO task: Phase 11
- Trace: all FR/TR/TEST; UCs 10230…10236

V²: Prove the subsystem behaves consistently across shared Web and Hybrid surfaces and preserves the Director boundary.

Deliverables:

- Execute D02: either migrate Director to segregated UI.Core ports now or retain and document the tested compatibility bridge with removal criteria.
- QBrain and QuadBrain contract tests using the actual configured client package.
- Web/Hybrid registration and scoped-lifetime validation.
- End-to-end bUnit journeys for every use case and operational state.
- aiUnit screenshot and accessibility comparison against every approved wireframe and storyboard asset.
- Windows Hybrid smoke and Linux `mcp-web` smoke on packaged binaries.
- No CI/CD dependency.

First RED tests:

- `tests/McpServerManager.Web.Tests/Requirements/RequirementsCrossHostRegistrationTests.cs`
- `tests/McpServerManager.Director.Tests/RequirementsDirectorParityTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsEndToEndComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsAccessibilityTests.cs`
- aiUnit scenario definitions and evidence under `tests/aiunit/requirements/`, keyed to every asset in `docs/wireframes/web-ui/requirements/_manifest.md`.

Expected RED: cross-host parity, final Director disposition, complete journeys, approved-asset comparisons, and packaged runtime smoke are absent.

Success-mock validation: full success journeys use controlled QBrain/QuadBrain fixtures before live smoke; auth and workspace changes are explicit in every fixture.

GREEN and refactor: close host-specific wiring only; do not fork shared behavior to make one host pass.

Coverage: preserve every prior line-coverage threshold; 100% of approved assets, routes, dialogs, system states, use cases, supported host registrations, and package-launch variants.

Gate: `Requirements.P11.CrossHost`, P0–P11, full unit, integration, bUnit, aiUnit, Windows Hybrid smoke, Linux Web smoke, traceability, architecture, and hostile validation.

Rollback: restore compatibility registrations; package changes remain versioned and previous package stays installable.

### Phase 12 — Closure, documentation, packaging handoff, and retrospective

- State: Draft
- TODO task: Phase 12
- Trace: all FR/TR/TEST/AC/UC and `PLAN-WEBREQS-001`

V²: Finish with reproducible evidence, truthful architecture, and a releasable local package rather than an implementation that is merely believed complete.

Deliverables:

- Full FR→TR→TEST→AC→UC→code→test evidence.
- XML documentation and dated change-log entries with canonical IDs, what changed, and why; no new CS1591 warnings.
- Structurizr proposed elements promoted to current only where verified.
- C4 diagrams, architecture README, operator configuration, audit-dependency status, migration notes, rollback notes, and package notes updated.
- Local package build for `mcp-web` and Director, if affected, by invoking the repository NUKE project's already-existing packaging targets unchanged; Windows and Linux payload inspection and generic-launcher validation.
- Matching hostile-validator Markdown and JSON receipts with AGREE.
- Retrospective and durable follow-up TODOs for legitimately deferred work.
- Release handoff. NuGet publish, production deployment, and Omarchy global installation require explicit release authorization.

First RED tests: no new product tests. Closure starts only after all prior groups are green. Documentation/traceability/package assertions must fail if evidence, IDs, payloads, launcher selection, or architecture status is missing.

GREEN and refactor: correct only evidence, docs, packaging metadata, or defects exposed by full validation; any behavioral defect returns to the owning feature phase and repeats its TDD cycle.

Coverage: no regression from prior thresholds; 100% traceability and approved-asset evidence; zero failed and zero skipped tests across the declared full scope.

Gate: `Requirements.P12.Closure`, every prior group, full unit and integration scopes, local package validation, configuration, traceability, architecture, XML documentation, and hostile validation.

Exit:

- Hostile validator issues AGREE receipts.
- Every completed phase has evidence.
- Blocked live-audit scope remains explicitly blocked if D03 is absent.
- `PLAN-WEBREQS-001` is marked done only when no required scope remains.
- Release action is handed to the operator without assuming publish authority.

Rollback: retain the last known-good package and additive compatibility boundary; release is not performed during planning or automatically during closure.

## 9. Data, migration, and compatibility strategy

- QBrain remains the only requirements data store; no Web schema or browser cache migration is introduced.
- New UI.Core contracts are additive through Phase 10.
- Existing requirements contracts are bridged at one compatibility boundary. No business rule is duplicated in the bridge.
- Director migration timing follows D02. Director never references Web.
- Existing placeholder workspace-assignment success behavior is not preserved as real behavior; it must call an approved service or return a typed unavailable result.
- Cleanup and obsolete removal occur only after two green validation cycles and cross-host proof.
- Rollback is registration- and package-based; no destructive requirement data backfill is planned.

## 10. Failure model

All phases preserve typed distinctions among:

- not found;
- validation;
- conflict or stale concurrency;
- permission denied;
- disconnected or unavailable;
- partial result;
- cancellation;
- malformed QuadBrain candidate;
- identifier collision;
- document generation or ingest failure;
- recovery replay versus idempotency conflict;
- audit dependency unavailable.

ViewModels preserve safe filters and drafts where the corresponding FR requires it. Razor renders state and dispatches actions; it does not interpret transport errors or reconstruct business outcomes.

## 11. Approval boundary

Approval of this document authorizes only the phase or phases the operator explicitly names. It does not authorize later phases, NuGet publishing, production deployment, remote installation, or destructive cleanup.

Until approval:

- no production code is written;
- no test code is written;
- no build target is added;
- no secondary NUKE project or launcher is added;
- no package is published or installed;
- `PLAN-WEBREQS-001` remains open;
- the active plan remains at operator review and decision closure.
