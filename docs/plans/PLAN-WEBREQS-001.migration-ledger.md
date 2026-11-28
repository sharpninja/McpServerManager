# PLAN-WEBREQS-001 migration ledger

Revision `migration-draft-20261127`. Source [Web Requirements Management BDPv4 plan](../architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md) at commit `15537b2a2f61213f23020aa9ad84ddc97fdfaa52`, SHA-256 `C37D086E97D00FDF02D4DC8E0CC09D50C7FF55D4053927A3DE1BCC259051549F`. The [v0.8 YAML draft](PLAN-WEBREQS-001.migration-draft.yaml) and [matching schema](BDPv4-QBrain-Implementation-Plan.schema.json) record a proposed conversion. The Markdown remains the currently recorded plan. Historical authority stays scoped to the phase and revision actually approved.

## Scope reconciliation

- **Carried, source lines 12–50.** QBrain-owned workspace requirements across Web and Windows Hybrid using host-neutral UI.Core CQRS and reusable ViewModels. The YAML carries all 13 in-scope and nine out-of-scope source bullets verbatim. It preserves local verification and package handoff. Publishing, deployment, remote installation, CI/CD, unrelated product work and changes to the existing package targets stay outside this authorization.
- **Linked, lines 52–70.** QBrain effective read `req-20261127T151843Z-64ba` returned 12 FRs, 14 TRs, 12 TEST requirements and 62 qualified ACs in this workspace. All 12 FR-to-TR and FR-to-TEST mapping sets matched the source. The [wiki ZIP](../requirements/requirements-wiki-documents.zip) is a byte-pinned historical projection. The effective QBrain read supplies the current IDs and catalog relationships.
- **Linked, lines 71–89.** The legacy progression was Draft, Planned, TestDesign, TestReady, Implementing, Validating and Complete, with Blocked and Cancelled as exceptions. The new gate declarations carry the behavior and ordering. QBrain owns actual task lifecycle, priority, dependencies and assignment.
- **Carried, lines 90–137.** Independent test-owned fake runs pass before matching production work. Wrong fake responses must fail the same assertions for the expected reason inside a passing harness. Then bind the identical cases, inputs, assertions and interaction checks to real behavior and run the current/prior groups and full D11 unit regression before separate validation. The source pins 90% line coverage for touched handlers, adapters and ViewModels and 100% scoped contract variants. Separate requirements NUKE owns `TestGroups`, `RequirementsCoverage`, `Test`, `ValidateConfig`, `ValidateTraceability` and `ValidateArchitecture`. The source retains exact commands, parameters and launcher paths.
- **Carried, lines 705–732.** Keep additive UI.Core contracts through Phase 10, one bridge, zero destructive data backfill, two green cross-host cycles before cleanup, and registration/package rollback. Preserve not found, validation, stale/conflict, permission, transport unavailability, partial result, cancellation, malformed candidate, collision, documents failure, recovery replay versus conflict, and audit dependency unavailability. Preserve safe filters and drafts where required. Razor renders and dispatches while the shared behavior interprets outcomes.
- **Carried, lines 733–745.** Approval is for explicitly named phases and immutable revisions. Later phase execution, test changes, build changes, installation, or independent publication require the applicable authority. This migration draft has no approval record.
- **Linked, lines 138–155.** D01 pins Structurizr `2026.10.26` and secondary `ValidateArchitecture`. D04 selects response-native document delivery. D05 requires opaque server-authored concurrency tokens. D06 leaves batch limits to QBrain and retains per-record results. D07 uses server-authored diagram staleness. D08 uses kind-specific get for ID collision checks until a supported dedicated check exists. D09 governs independent cross-machine review using supplied TRX and no reviewer build or tests.
- **Superseded, lines 145–155.** D02's Director work is superseded by D12. The repo-wide unit inventory and its separation check still apply. D10's Phase 0-only skip exception is superseded by D11. The full-unit command must report exactly the six permitted skips below, each once with reason `Copilot tests are disabled.`, and zero failures and other skips. All targeted and cumulative groups require zero skips.
- **Carried, operator policy.** `MEMORY-PROCEDURE-103` and turn `req-20261126T203531Z-cqrs-acceptance` allow services or CQRS handlers to satisfy an entire criterion with evidence. UI proof is required where the criterion specifies UI behavior.
- **Unresolved, D03.** QBrain's authoritative audit-query dependency lacks a verified contract for paging, retention, authorization, correlation and redaction. Preserve explicit authoritative-unavailable behavior. Live audit remains blocked independently of progress on the unavailable-state behavior.

## Migration and approval status

1. **Slice identities and artifact edges resolved.** The initial reconciliation found no separate slice TODO IDs. Native Task Group reads returned `method_not_found` (`req-20261127T151851Z-daa1`) and `Unknown client: TaskGroups` (`req-20261127T151852Z-cb73`). The approved TODO-backed workflow subsequently provisioned and read back all 13 bindings. The v0.8 inline slice references and 126 typed artifact edges are bound. See [Provisioned bindings and validation](#provisioned-bindings-and-validation) for the exact IDs and receipts.
2. **UI design approved and traced.** The operator approved the UI on 2026-11-28. The seven linked use cases resolve and have stable storyboard frame and branch traces. There is no separate use-case approval gate. AssetReview opened the manifest, and the pinned upstream graph code simulated the required paths. The simulation satisfies the storyboard path-walk requirement. See [UI design trace](#ui-design-trace).
3. **C4 evidence recorded.** Pinned Structurizr validation exited 0 on the exact DSL. The [C4 review](../receipts/migration/PLAN-WEBREQS-001/structurizr-view-review.md) identifies and hashes all 14 rendered views. The shared checkout's source base identifies the plan baseline. Historical Phase 0/1 evidence retains its own source fingerprints.
4. **Ownership approved and recorded.** On 2026-11-28, Payton Byrd approved Codex as implementation owner and delivery owner for all 13 slices, and Payton Byrd as owner of the six previously unassigned baselines. The approval is recorded in MCP turn `req-20261128T115328Z-webreqs-approved-owners`. Planned artifacts retain their verified QBrain producers. The saved plan passes both the v0.8 draft and strict `approvalCandidate` schema checks. Phase 10 live audit remains conditional on D03. Execution evidence is due at its authorized gates.

## UI design trace

The [versioned AssetReview manifest](../wireframes/web-ui/requirements/_manifest.md) has SHA-256 F8B7E3000DB3B6054C21F9AB85C20430EB8EE545DFC04DC2F6F99264DE4C4FB6. The [headless walk receipt](../receipts/migration/PLAN-WEBREQS-001/assetreview-storyboard-validation.json) records SVG hashes, 46 stable frames, 46 transitions, 17 terminal paths, and six retry-and-exit simulations using the upstream graph parser at 84f1e4640b544ebc7bdebdffb45570677449c300. Each owning slice has an acceptanceTrace with the canonical criterion and TEST IDs.

- **Use case 10230, flow 10358**. requirements-author-map for PHASE-WEBREQS-003. Steps and frames 529 → catalog, 530 → identifier, 531 → criteria, 532 → submit, 532 → refreshed, 532 → correct, 532 → leave-draft. Branches and loops submit → refreshed (Saved), submit → correct (Validation or collision requires correction), correct → identifier (Return to the draft). Catalog requirements and plan criterion references FR-WEB-005 (AC-WEB-005-01, AC-WEB-005-02, AC-WEB-005-03, AC-WEB-005-04) / FR-WEB-006 (AC-WEB-006-01, AC-WEB-006-02, AC-WEB-006-03, AC-WEB-006-04, AC-WEB-006-05) / FR-WEB-007 (AC-WEB-007-01, AC-WEB-007-02, AC-WEB-007-03, AC-WEB-007-04).
- **Use case 10231, flow 10359**. requirements-coverage for PHASE-WEBREQS-004. Steps and frames 533 → overview, 534 → filter, 535 → repair, 536 → refresh, 535 → repair-error, 535 → leave-repair. Branches and loops repair → refresh (Stored repair), repair → repair-error (Actionable repair error), repair-error → filter (Return to the matrix filters). Catalog requirements and plan criterion references FR-WEB-008 (AC-WEB-008-01, AC-WEB-008-02, AC-WEB-008-03, AC-WEB-008-04) / FR-WEB-004 (AC-WEB-004-01, AC-WEB-004-02, AC-WEB-004-03, AC-WEB-004-04) / FR-WEB-007 (AC-WEB-007-01, AC-WEB-007-02, AC-WEB-007-03, AC-WEB-007-04).
- **Use case 10232, flow 10360**. requirements-layer-scope for PHASE-WEBREQS-005. Steps and frames 537 → choose-layer, 538 → layer-editor, 539 → scope, 540 → effective, 539 → scope-error, 539 → leave-scope. Branches and loops scope → effective (Valid scope keys), scope → scope-error (Invalid layer reference), scope-error → scope (Review the scope keys). Catalog requirements and plan criterion references FR-WEB-009 (AC-WEB-009-01, AC-WEB-009-02, AC-WEB-009-03, AC-WEB-009-04).
- **Use case 10233, flow 10361**. requirements-recovery for PHASE-WEBREQS-006. Steps and frames 541 → recovery-boundary, 542 → dry-run, 543 → authorize, 544 → inspect, 544 → applied, 544 → replay, 544 → conflict. Branches and loops inspect → applied (Atomic apply succeeded), inspect → replay (Same payload replays stored result), inspect → conflict (Same key with a different payload). Catalog requirements and plan criterion references FR-WEB-010 (AC-WEB-010-01, AC-WEB-010-02, AC-WEB-010-03, AC-WEB-010-04, AC-WEB-010-05).
- **Use case 10234, flow 10362**. requirements-documents for PHASE-WEBREQS-007. Steps and frames 545 → choose-operation, 546 → ingest, 547 → generate, 548 → result, 548 → complete, 548 → error, 548 → finish-with-errors. Branches and loops choose-operation → ingest (Confirm direct ingest), choose-operation → generate (Generate workspace documents), result → complete (Review content or download metadata), result → error (Review errors and retain retry context), error → choose-operation (Return to document operations). Catalog requirements and plan criterion references FR-WEB-011 (AC-WEB-011-01, AC-WEB-011-02, AC-WEB-011-03, AC-WEB-011-04).
- **Use case 10235, flow 10363**. requirements-use-cases for PHASE-WEBREQS-008 and PHASE-WEBREQS-009. Steps and frames 549 → catalog, 550 → aggregate, 551 → graph-edit, 552 → render, 552 → coverage, 551 → graph-recovery, 551 → leave-graph. Branches and loops graph-edit → render (Saved QBrain graph), graph-edit → graph-recovery (Validation or unsaved changes), graph-recovery → graph-edit (Return to the editable graph). Catalog requirements and plan criterion references FR-WEB-012 (AC-WEB-012-01, AC-WEB-012-02, AC-WEB-012-03, AC-WEB-012-04) / FR-WEB-013 (AC-WEB-013-01, AC-WEB-013-02, AC-WEB-013-03, AC-WEB-013-04) / FR-WEB-008 (AC-WEB-008-01, AC-WEB-008-02, AC-WEB-008-03, AC-WEB-008-04).
- **Use case 10236, flow 10364**. requirements-governance for PHASE-WEBREQS-002 and PHASE-WEBREQS-010. Steps and frames 553 → overview, 553 → audit-unavailable, 556 → operational-states, 556 → retry, 556 → permission, 556 → leave-retry. Branches and loops operational-states → retry (Retry or refresh safely), operational-states → permission (Review access or navigate away), retry → overview (Refresh workspace health). Catalog requirements and plan criterion references FR-WEB-014 (AC-WEB-014-01, AC-WEB-014-02, AC-WEB-014-03, AC-WEB-014-04) / FR-WEB-015 (AC-WEB-015-01, AC-WEB-015-02, AC-WEB-015-03, AC-WEB-015-04) / FR-WEB-004 (AC-WEB-004-01, AC-WEB-004-02, AC-WEB-004-03, AC-WEB-004-04).

D03 defers use case 10236 steps 554 and 555 until the authoritative live-audit contract is available. The walk covers steps 553 and 556 for unavailability and operational states. The linked simulation receipt records the path coverage for the UI gate.

## Historical evidence

- **Linked, Phase 0 lines 158–224.** The legacy charter cites R14 final AGREE at 100/100, 15 reviewed claims, nine scoped criteria and one exclusion. Its baseline full suite reported 945 passed of 951 with the six D10 skips. D11 governs future full-unit scope. See the [R14 verdict](../receipts/hv/phase0-r14-20261126T082009/verdict.json) and paired recordings in its receipt directory.
- **Linked, Phase 1 lines 225–291.** The legacy charter cites R7 overall AGREE at 100/100, 62 PASS, 0 FAIL, 0 UNKNOWN, Task 1 AGREE at 100/100, 61 PASS, 0 FAIL, 0 UNKNOWN, and no Phase 0 regression. Historical cumulative scope passed 238 and full unit reported 1,090 passed of 1,096, with the six D11 skips and zero failures. See the [R7 verdict](../receipts/hv/phase1-r7-20261127T005522/verdict.json) and its paired recordings. MCP session `Codex-20261127T070259Z-webreqs-r7-review`, turn `req-20261127T070259Z-webreqs-r7-review`.
- **Linked, current QBrain acceptance read.** Four accepted criteria appeared in the scoped read: `AC-WEB-006-03`, `AC-TR-WEB-ARCH-004-01`, `AC-TR-WEB-ARCH-004-02`, `AC-TR-WEB-QUALITY-016-01`. This is an observation of canonical AC flags. Past reviewer scores and test counts do not update individual flags.
- **Linked, D11 exact names.** The source map is [PermanentlySkippedCopilotTests](../../build-requirements/RequirementsGatePlanner.cs).

- `McpServerManager.Core.Tests.Integration.CommandRoundTripTests.CopilotPlanCommand_DispatchesThroughDispatcher`
- `McpServerManager.Core.Tests.Integration.DiContainerTests.ServiceProvider_Resolves_UiCoreTodoCopilotTarget`
- `McpServerManager.UI.Core.Tests.TodoViewModelTests.TodoListHostViewModel_CopilotStatusCommand_SelectsProvidedEntry`
- `McpServerManager.UI.Core.Tests.TodoViewModelTests.TodoListHostViewModel_CopilotPlanCommand_SelectsProvidedEntry`
- `McpServerManager.UI.Core.Tests.TodoViewModelTests.TodoListHostViewModel_CopilotImplementCommand_SelectsProvidedEntry`
- `McpServerManager.Web.Tests.TodoDetailPromptTests.TodoDetailPage_RendersThreeCopilotButtons_WhenTodoLoaded`

## Phase inventory and pending artifact relationships

The scope, charter items and requirements references below carry forward from the pinned source. A reference to a test file or planned input is a charter obligation. Only listed method-level evidence in the Phase 1 gate inventory is transcribed as a specific test mapping. Owning subsets for shared criteria and exact test-to-AC mappings in later phases remain to be verified. Historical task marks are evidence in this ledger; QBrain retains live status.

The baseline registry pins eight currently available artifacts. Once slice identities resolve, add typed version edges for the phase inputs and outputs below. Check design and mock inputs at slice entry, earlier implementation outputs at execution entry, and exact production and validation evidence at their owning exits. The charter list and cumulative group inventory retain order without prescribing a parallel dispatch or an unverified QBrain dependency graph.

### PHASE-WEBREQS-000 Governance, quality-gate bootstrap, and baseline

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L158-L224). Make every later slice mechanically enforce Byrd v4 locally before feature code begins.
- **Linked scope** to TR-WEB-ARCH-004, TR-WEB-QUALITY-016, TEST-WEB-015. Use cases: . Cumulative group order: Requirements.P0.Gates.
- **Unresolved typed relationships.** Input: Pinned source, requirement catalog, C4 model, package configuration and existing unit inventory. Output: Secondary gate project, independent launchers, cumulative group inventory and governance/baseline receipts.
- **Linked deliverables.**
  - Create `build-requirements/Requirements.Build.csproj` as a secondary NUKE project with an isolated build class and helper sources.
  - Create independent `requirements-build.ps1` and `requirements-build.sh` launchers that execute only the secondary project.
  - Add secondary-project `TestGroups`, `RequirementsCoverage`, `Test`, `ValidateConfig`, `ValidateTraceability`, and `ValidateArchitecture` targets without modifying the existing repository NUKE project or its launchers.
  - Add deterministic test-group traits and group-to-project filters.
  - Pin and validate a Structurizr CLI version.
  - Capture baseline build, test counts, existing skips, coverage, warnings, C4 validation, and current package build behavior.
  - Resolve D01 through D09 or mark the dependent phase Blocked.
  - Record the PlanningDecision entries in the session log and TODO.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.Web.Tests/Architecture/RequirementsBuildGateTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsTraceabilityGateTests.cs`
- **Linked exit.**
  - All local gate commands exist and return deterministic pass/fail status.
  - Isolation tests prove the secondary project does not reference or modify the repository NUKE project and that the existing build files are byte-for-byte unchanged by the phase.
  - Structurizr validates with the pinned version.
  - Baseline evidence and every PlanningDecision are recorded.
  - No feature phase remains Planned if one of its required decisions is open.
  - Hostile validator agrees with the gate bootstrap.
- `Success-mock validation` invoke the secondary target contract against a fake test runner and fake trace inventory; prove target selection, non-zero failure propagation, zero-skip enforcement, coverage threshold behavior, and that no path loads or modifies the existing repository NUKE project.
- `GREEN and refactor` implement the isolated project, launchers, targets, and shared gate helpers without changing application behavior or any existing NUKE source; remove duplicate command construction inside the secondary project only.
- `Coverage` 100% of the gate contract cases and failure branches; line coverage is not used for declarative NUKE glue. The full existing unit scope must still have zero failures. Existing skipped tests are baseline defects to resolve or exclude from the declared unit scope by an approved PlanningDecision; they may not be silently accepted.
- `Rollback` remove only `build-requirements/`, `requirements-build.ps1`, `requirements-build.sh`, and their tests; the existing NUKE project requires no restoration because it is never changed.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: the secondary NUKE project, independent launchers, required targets, parameters, trace rules, architecture checks, and isolation assertions are absent.
- **Superseded skip text.** D11 controls current full-unit handling. The source retains the dated D10 receipts.

### PHASE-WEBREQS-001 Host-neutral contracts, ports, CQRS, reusable state, and compatibility

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L225-L291). Establish one testable shared model and orchestration boundary before any page implements behavior.
- **Linked scope** to FR-WEB-004, FR-WEB-005, FR-WEB-006, FR-WEB-007, FR-WEB-008, FR-WEB-009, FR-WEB-010, FR-WEB-011, FR-WEB-012, FR-WEB-013, FR-WEB-014, FR-WEB-015, TR-WEB-ARCH-004, TR-WEB-QUALITY-016, TEST-WEB-004, TEST-WEB-005, TEST-WEB-006, TEST-WEB-007, TEST-WEB-008, TEST-WEB-009, TEST-WEB-010, TEST-WEB-011, TEST-WEB-012, TEST-WEB-013, TEST-WEB-014, TEST-WEB-015. Use cases: 10230, 10231, 10232, 10233, 10234, 10235, 10236. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation.
- **Unresolved typed relationships.** Input: Pinned contract scope and Phase 0 gate rules for design/mock; Phase 0 baseline and exact configured dependencies for implementation. Output: Shared contracts, ports, CQRS and ViewModel foundation, compatibility boundary and both host registrations.
- **Linked deliverables.**
  - UI.Core domain records for requirement kinds, keys, summaries, native detail, criteria, mappings, layers/effective results, recovery, documents, use cases, graphs/diagrams, audit, paging, typed failures, concurrency, and operation results.
  - Interface-segregated cancellation-aware ports for catalog, traceability, layers, recovery, documents, use cases, audit, and identifier generation.
  - CQRS commands and queries grouped by capability; messages contain primitives and host-neutral domain DTOs only.
  - Handlers for authorization, sequencing, typed failure translation, and deterministic refresh outcomes.
  - Reusable state and ViewModel foundations with no network, filesystem, process, or service-construction work.
  - One compatibility boundary for existing `RequirementsMessages.cs`, `IRequirementsApiClient`, and existing requirement ViewModels.
  - Scoped DI registration contract shared by Web and Hybrid.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementContractRoundTripTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsMessageShapeTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsHandlerSuccessTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsViewModelDispatchTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsBoundaryTests.cs`
  - `tests/McpServerManager.Web.Tests/RequirementsFoundationHostTests.cs`
  - `tests/McpServerManager.Web.Tests/Architecture/RequirementsGateBehaviorTests.cs` (cumulative executable trace)
- **Linked exit.**
  - UI.Core is host-neutral and interface-segregated.
  - Web and Hybrid can resolve the same scoped graph.
  - Architecture and traceability gates pass.
  - Hostile validator agrees.
- `Success-mock validation` successful substitutes return every native result variant; handlers make the expected call once, make no unrelated calls, preserve workspace-independent data, and return deterministic refresh scopes.
- `GREEN and refactor` add the smallest contracts and orchestration needed by later phases; centralize mapping and typed failures; keep page/rendering types out of UI.Core.
- `Coverage` 100% supported kind/result/failure contract cases; at least 90% line coverage on touched handlers and ViewModels.
- `Gate` `Requirements.P1.Foundation` plus all Phase 0 gates.
- `Rollback` additive contracts can remain unused behind the existing compatibility boundary.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: missing records, ports, messages, handlers, ViewModels, registration, and lossless compatibility mapping.
- **Superseded Director text.** D12 controls scope. The source retains the recorded decision chronology.

### PHASE-WEBREQS-002 Requirements shell, overview, workspace scope, and operational states

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L292-L329). Give users a trustworthy entry point that always shows which workspace and authority they are viewing.
- **Linked scope** to FR-WEB-004, FR-WEB-015, TR-WEB-SHELL-004, TR-WEB-OPS-015, TEST-WEB-004, TEST-WEB-015. Use cases: 10236. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell.
- **Unresolved typed relationships.** Input: Approved 00/01/11 states and shell contracts for design/mock; Phase 1 shared contracts and registration for execution. Output: Workspace-scoped routes and shell, health/capability summaries, invalidation and operational states.
- **Linked deliverables.**
  - Requirements navigation entry and route hierarchy.
  - Shared shell, overview, toolbar, filters, notices, retry controls, and state presenters.
  - QBrain-derived health and coverage summaries only.
  - Workspace-change invalidation through `WorkspaceContextViewModel.ChangeVersion`.
  - Permission-aware actions, focus management, status announcements, and route/query preservation.
  - Approved assets 00, 01, and 11.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsShellViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsShellComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsOverviewComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsOperationalStateTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsWorkspaceSwitchTests.cs`
- `Success-mock validation` successful overview and permission substitutes produce the approved state; workspace switch proves the old snapshot is never presented as current.
- `GREEN and refactor` implement shared components and ViewModel projections; move no business rules into Razor.
- `Coverage` every AC on FR-WEB-004 and the Phase 2 subset of FR-WEB-015; at least 90% line coverage on touched handlers and ViewModels; 100% shell state variants.
- `Gate` `Requirements.P2.Shell`, then P0–P2, full unit, bUnit, traceability, architecture, and hostile validation.
- `Rollback` remove route/nav registration and shared shell components; no server state changes.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: routes, shell state, overview projection, invalidation, and accessible state presenters are absent.

### PHASE-WEBREQS-003 Catalog, editor, Markdown, acceptance criteria, CRUD, batch, delete, and blank ID

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L330-L370). Let authorized users safely maintain native requirement records without losing drafts, fields, criteria, or workspace authority.
- **Linked scope** to FR-WEB-005, FR-WEB-006, FR-WEB-007, FR-WEB-015, TR-WEB-CATALOG-005, TR-WEB-ID-006, TR-WEB-CRITERIA-007, TEST-WEB-005, TEST-WEB-006, TEST-WEB-007, TEST-WEB-015. Use cases: 10230. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog.
- **Unresolved typed relationships.** Input: Approved 02/03 states and catalog/ID contracts for design/mock; shared foundation and shell for execution. Output: Catalog and editor, native requirement/criterion operations, document tabs and assisted ID flow.
- **Linked deliverables.**
  - Catalog filter, paging, selection, and supported batch behavior.
  - FR, TR, and TEST detail/edit forms with native fields and layer scope.
  - Accessible Raw and Rendered Markdown tabs using safe rendering with embedded HTML disabled.
  - Structured criteria add, edit, order, satisfied state, evidence, remove, and TODO-copy review.
  - Create, update, delete confirmation, typed validation/conflict/permission failures, and draft preservation.
  - Blank-ID flow through QuadBrain chat completions; exact-one-candidate parsing; kind grammar; D08 collision query; editable confirmation; normal QBrain create.
  - Approved assets 02 and 03.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementCatalogHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementEditorViewModelTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/AcceptanceCriteriaHandlerTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/QuadBrainIdentifierGeneratorTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementEditorComponentTests.cs`
- `Success-mock validation` all success substitutes return realistic native records; generated-ID tests prove create is not called before confirmation and no mutation occurs on generation, grammar, collision, or permission failure.
- `GREEN and refactor` implement one end-to-end create/read/update/delete path first, then batch and criteria; reuse existing safe Markdown rendering rather than duplicate it.
- `Coverage` 100% FR/TR/TEST field, criteria operation, and typed failure variants; every AC on FR-WEB-005…007; at least 90% line coverage on touched handlers, adapters, and ViewModels.
- `Gate` `Requirements.P3.Catalog`, then P0–P3, full unit, bUnit, QBrain/QuadBrain contract tests, traceability, architecture, and hostile validation.
- `Rollback` feature routes/actions can be disabled while preserving the shell; no client-side migration; QBrain remains authoritative.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: native detail round-trip, Markdown tabs, criteria operations, mutation sequencing, and identifier workflow are absent.

### PHASE-WEBREQS-004 Traceability, coverage, and supported gap repair

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L371-L406). Make missing coverage actionable while distinguishing supported repair from unsupported server behavior.
- **Linked scope** to FR-WEB-008, FR-WEB-015, TR-WEB-TRACE-008, TR-WEB-OPS-015, TEST-WEB-008, TEST-WEB-015. Use cases: 10231. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability.
- **Unresolved typed relationships.** Input: Approved 04 states and mapping/coverage contracts for design/mock; shared catalog and navigation for execution. Output: Traceability/coverage views, supported repair and replay/guard receipts.
- **Linked deliverables.**
  - Matrix joins FR-to-TR, FR-to-TEST, criteria completion, Realizes links, and diagram state.
  - All approved filters with stable navigation context.
  - Supported mapping and Realizes repairs only.
  - Partial-failure projection and authoritative refresh.
  - Approved asset 04.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityQueryHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementTraceabilityApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsTraceabilityComponentTests.cs`
- `Success-mock validation` independent success substitutes prove the join and refresh logic without browser authority; partial success remains explicitly partial.
- `GREEN and refactor` implement read projection before repair commands; centralize coverage computation from authoritative DTOs.
- `Coverage` every matrix column, filter, gap class, repair outcome, and AC; at least 90% line coverage on touched handlers, adapters, and ViewModels.
- `Gate` `Requirements.P4.Traceability`, then P0–P4 and standard gates.
- `Rollback` disable repair actions while retaining read-only matrix; no data backfill.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: joined projection, filters, repairs, and refresh scopes are absent.

### PHASE-WEBREQS-005 Layers, current-layer selection, and effective requirements

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L407-L442). Let users understand which requirements apply without confusing layer catalog ownership with workspace selection.
- **Linked scope** to FR-WEB-009, FR-WEB-015, TR-WEB-LAYER-009, TR-WEB-OPS-015, TEST-WEB-009, TEST-WEB-015. Use cases: 10232. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers.
- **Unresolved typed relationships.** Input: Approved 05/06 states and layer contracts for design/mock; foundation and workspace context for execution. Output: Layer editor, effective-set inspection and workspace layer/scope updates.
- **Linked deliverables.**
  - Layer list/create/update with immutable key and order after create.
  - Scope-start and optional scope-end validation.
  - Workspace API current-layer selection and Requirements API effective resolution.
  - Concurrency behavior from D05.
  - Approved assets 05 and 06.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerComponentTests.cs`
- `Success-mock validation` Workspace and Requirements substitutes prove each call goes to the correct owner and no duplicate mutation occurs.
- `GREEN and refactor` implement read/effective flow, then create/update/current selection; share layer selectors with the editor.
- `Coverage` every layer result, scope validation, ownership path, conflict, and AC; at least 90% line coverage on touched code.
- `Gate` `Requirements.P5.Layers`, then P0–P5 and standard gates.
- `Rollback` retain read-only effective view; disable mutation routes; no layer migration.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: split service ownership, immutability, effective projection, and concurrency handling are absent.

### PHASE-WEBREQS-006 Exceptional recovery

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L443-L479). Permit bounded repair after store failures without turning recovery into a second editor or weakening idempotency.
- **Linked scope** to FR-WEB-010, FR-WEB-015, TR-WEB-RECOVERY-010, TR-WEB-OPS-015, TEST-WEB-010, TEST-WEB-015. Use cases: 10233. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery.
- **Unresolved typed relationships.** Input: Approved 07/08 states and recovery contract for design/mock; exact layer and catalog scope for execution. Output: Recovery planning, payload-bound preview and apply/replay/conflict behavior.
- **Linked deliverables.**
  - Recovery payload editor limited to supported FR/TR/TEST fields.
  - Exact payload hash and idempotency-key retention.
  - Dry-run plan, explicit confirmation, atomic apply, replay, conflict, and run lookup.
  - Copy that excludes unsupported mappings, deletion, notes, criteria, and scope.
  - Approved assets 07 and 08.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHashTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryComponentTests.cs`
- `Success-mock validation` dry run and apply success substitutes receive byte-for-byte equivalent normalized payload content, identical hash, and identical key; failure tests prove apply cannot bypass review.
- `GREEN and refactor` implement plan and run lookup first, then confirmed apply; keep hashing deterministic and centralized.
- `Coverage` 100% supported field, action, replay, conflict, validation, and atomic-outcome variants; every AC; at least 90% line coverage.
- `Gate` `Requirements.P6.Recovery`, then P0–P6 and standard gates.
- `Rollback` disable apply while retaining plan and lookup; QBrain idempotency prevents duplicate accepted writes.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: payload identity, sequencing, replay/conflict, and bounded field model are absent.

### PHASE-WEBREQS-007 Requirements document ingest and generation

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L480-L516). Move requirements documents into and out of QBrain without hiding direct-apply semantics or crossing workspace boundaries.
- **Linked scope** to FR-WEB-011, FR-WEB-015, TR-WEB-DOCS-011, TR-WEB-OPS-015, TEST-WEB-011, TEST-WEB-015. Use cases: 10234. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents.
- **Unresolved typed relationships.** Input: Approved 09 states and response-native contracts for design/mock; existing requirements context for execution. Output: Document ingest and generation with typed errors and correct output forms.
- **Linked deliverables.**
  - Markdown and wiki ingest with explicit direct-apply confirmation.
  - Created, updated, deleted, skipped, and error projection.
  - Functional, technical, testing, mapping, matrix, and all generation selectors.
  - D04 response-native download/export handling.
  - Approved asset 09.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentWorkspaceIsolationTests.cs`
- `Success-mock validation` each format and result form succeeds through the correct workspace client; no unsupported preview is asserted as authoritative.
- `GREEN and refactor` implement generation/download before direct-apply ingest; centralize format and result mapping.
- `Coverage` 100% supported selector, format, result category, transfer variant, permission, and failure paths; every AC; at least 90% line coverage.
- `Gate` `Requirements.P7.Documents`, then P0–P7 and standard gates.
- `Rollback` disable ingest while retaining generation; no local document store.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: confirmation, result projection, selectors, transfer behavior, and isolation are absent.

### PHASE-WEBREQS-008 Use-case aggregates, lifecycle, products, Realizes, and coverage

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L517-L553). Manage behavioral requirements as first-class aggregates and connect them to functional requirements without duplicating workflow logic.
- **Linked scope** to FR-WEB-012, FR-WEB-015, TR-WEB-USECASE-012, TR-WEB-OPS-015, TEST-WEB-012, TEST-WEB-015. Use cases: 10235. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents, Requirements.P8.UseCases.
- **Unresolved typed relationships.** Input: Approved 12/13 states and use-case contracts for design/mock; requirements and coverage links for execution. Output: Use-case aggregates, lifecycle, product membership, Realizes and coverage.
- **Linked deliverables.**
  - Catalog and aggregate CRUD.
  - Actors, preconditions, postconditions, ordered flows and steps, special requirements, extension points.
  - Approval lifecycle, product membership, Realizes links, and QBrain coverage.
  - Approved assets 12 and 13.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseAggregateContractTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/UseCaseApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/UseCaseCatalogComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/UseCaseEditorComponentTests.cs`
- `Success-mock validation` complete successful aggregates round-trip without reordered steps or lost fields; lifecycle and Realizes calls remain distinct and refresh authoritative coverage.
- `GREEN and refactor` implement read/catalog, then edit, then lifecycle/product/Realizes commands.
- `Coverage` 100% aggregate element, ordering, lifecycle, product, Realizes, conflict, and permission variants; every AC; at least 90% line coverage.
- `Gate` `Requirements.P8.UseCases`, then P0–P8 and standard gates.
- `Rollback` preserve read-only catalog/detail while disabling mutation commands; no data migration.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: aggregate mapping, ordering, lifecycle, product, Realizes, and coverage behavior are absent.

### PHASE-WEBREQS-009 Persisted graph authoring and generated diagrams

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L554-L589). Keep diagram source authoritative and editable while preserving the last valid rendering when graph or aggregate state is invalid or stale.
- **Linked scope** to FR-WEB-013, FR-WEB-015, TR-WEB-DIAGRAM-013, TR-WEB-OPS-015, TEST-WEB-013, TEST-WEB-015. Use cases: 10235. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents, Requirements.P8.UseCases, Requirements.P9.Diagrams.
- **Unresolved typed relationships.** Input: Approved 14 states and graph/version contracts for design/mock; persisted use-case identity and scope for execution. Output: Schema-v1 graph persistence and output diagrams with stale handling.
- **Linked deliverables.**
  - Schema-v1 graph round trip with system boundary, actor nodes, use-case nodes, positions, and supported edges.
  - Add, move, edit, connect, remove, validation, unsaved protection, and D07 stale behavior.
  - Mermaid and PlantUML from persisted graph; sequence views from current flows and steps.
  - Approved asset 14.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseGraphContractTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramApiClientAdapterTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramComponentTests.cs`
- `Success-mock validation` graph-save and generation substitutes prove the correct source is used; invalid/stale responses never replace the last valid diagram.
- `GREEN and refactor` implement read/render, then edit/save, then stale and failure recovery.
- `Coverage` 100% supported node/edge/edit/generation/stale/failure variants; every AC; at least 90% line coverage.
- `Gate` `Requirements.P9.Diagrams`, then P0–P9 and standard gates.
- `Rollback` revert to read-only generated diagrams; persisted QBrain graph remains intact.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: graph round trip, editor operations, source separation, stale protection, and last-valid rendering are absent.

### PHASE-WEBREQS-010 Audit dependency and authoritative unavailable behavior

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L590-L631). Be honest about accountability: show durable QBrain history when it exists and a clear unavailable state when it does not.
- **Linked scope** to FR-WEB-014, FR-WEB-015, TR-WEB-AUDIT-014, TR-WEB-OPS-015, TEST-WEB-014, TEST-WEB-015. Use cases: 10236. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents, Requirements.P8.UseCases, Requirements.P9.Diagrams, Requirements.P10.Audit.
- **Unresolved typed relationships.** Input: Approved 10 state and D03 contract status for design/mock; workspace/permission context for execution. Output: Explicit audit-unavailable behavior; conditional live audit only when verified authority exists.
- **Linked deliverables.**
  - Host-neutral audit query/result/filter/page contracts.
  - Authoritative-unavailable adapter and UI while D03 is unresolved.
  - When D03 is resolved, durable query adapter, filters, paging, details, redaction, authorization, recovery correlation, and ordinary mutation correlation.
  - No browser-derived fallback.
  - Approved asset 10.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditContractTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditHandlerTests.cs`
  - `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditViewModelTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementAuditUnavailableComponentTests.cs`
  - Deferred-but-not-skipped integration tests are created only when D03 exists; until then they remain a blocked TODO and are not part of a declared executable gate.
- **Linked exit distinction.**
  - FR-WEB-014 may be satisfied for the current server state by AC-WEB-014-04 and the authoritative-unavailable UI.
  - The live-audit sub-slice remains Blocked, not skipped or falsely complete, until D03 is supplied.
- `Success-mock validation` unavailable result produces the approved state and no local event synthesis. After D03, successful authoritative pages preserve server redaction and correlations.
- `GREEN and refactor` implement unavailable behavior first. Implement the live adapter only after the server contract is approved.
- `Coverage` 100% unavailable, permission, redaction, paging, filter, and detail variants that exist in the approved contract; every currently implementable AC; at least 90% line coverage on touched code.
- `Gate` `Requirements.P10.Audit`, then P0–P10 and standard gates.
- `Rollback` remove live adapter registration and return to explicit authoritative-unavailable.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: audit contracts and explicit authoritative-unavailable behavior are absent.
- **Unresolved D03.** Preserve the unavailable-only result and keep live audit blocked until the authoritative contract exists.

### PHASE-WEBREQS-011 Web and Hybrid integration, visual and accessibility validation, and smoke

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L632-L667). Prove the subsystem behaves consistently across shared Web and Hybrid surfaces.
- **Linked scope** to FR-WEB-004, FR-WEB-005, FR-WEB-006, FR-WEB-007, FR-WEB-008, FR-WEB-009, FR-WEB-010, FR-WEB-011, FR-WEB-012, FR-WEB-013, FR-WEB-014, FR-WEB-015, TR-WEB-ARCH-004, TR-WEB-AUDIT-014, TR-WEB-CATALOG-005, TR-WEB-CRITERIA-007, TR-WEB-DIAGRAM-013, TR-WEB-DOCS-011, TR-WEB-ID-006, TR-WEB-LAYER-009, TR-WEB-OPS-015, TR-WEB-QUALITY-016, TR-WEB-RECOVERY-010, TR-WEB-SHELL-004, TR-WEB-TRACE-008, TR-WEB-USECASE-012, TEST-WEB-004, TEST-WEB-005, TEST-WEB-006, TEST-WEB-007, TEST-WEB-008, TEST-WEB-009, TEST-WEB-010, TEST-WEB-011, TEST-WEB-012, TEST-WEB-013, TEST-WEB-014, TEST-WEB-015. Use cases: 10230, 10231, 10232, 10233, 10234, 10235, 10236. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents, Requirements.P8.UseCases, Requirements.P9.Diagrams, Requirements.P10.Audit, Requirements.P11.CrossHost.
- **Unresolved typed relationships.** Input: Approved manifests, source-confirmed host paths and pinned fixtures for design/mock; exact cumulative candidate and package inputs for host verification. Output: Web/Hybrid registration and journey evidence, aiUnit and accessibility evidence, Windows Hybrid and Linux Web smoke.
- **Linked deliverables.**
  - QBrain and QuadBrain contract tests using the actual configured client package.
  - Web/Hybrid registration and scoped-lifetime validation.
  - End-to-end bUnit journeys for every use case and operational state.
  - aiUnit screenshot and accessibility comparison against every approved wireframe and storyboard asset.
  - Windows Hybrid smoke and Linux `mcp-web` smoke on packaged binaries.
  - No CI/CD dependency.
- **Linked named acceptance and negative-control tests.**
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsCrossHostRegistrationTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsEndToEndComponentTests.cs`
  - `tests/McpServerManager.Web.Tests/Requirements/RequirementsAccessibilityTests.cs`
  - aiUnit scenario definitions and evidence under `tests/aiunit/requirements/`, keyed to every asset in `docs/wireframes/web-ui/requirements/_manifest.md`.
- `Success-mock validation` full success journeys use controlled QBrain/QuadBrain fixtures before live smoke; auth and workspace changes are explicit in every fixture.
- `GREEN and refactor` close host-specific wiring only; do not fork shared behavior to make one host pass.
- `Coverage` preserve every prior line-coverage threshold; 100% of approved assets, routes, dialogs, system states, use cases, supported host registrations, and package-launch variants.
- `Gate` `Requirements.P11.CrossHost`, P0–P11, full unit, integration, bUnit, aiUnit, Windows Hybrid smoke, Linux Web smoke, traceability, architecture, and hostile validation.
- `Rollback` restore compatibility registrations; package changes remain versioned and previous package stays installable.
- **Carried negative control.** Prove the existing assertions reject the corresponding behavior under a deliberately wrong test-owned fake. Legacy missing-behavior inventory: cross-host parity, complete journeys, approved-asset comparisons, and packaged runtime smoke are absent.

### PHASE-WEBREQS-012 Closure, documentation, packaging handoff, and retrospective

- **Carried** from the [source charter](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L668-L704). Finish with reproducible evidence, truthful architecture, and a releasable local package rather than an implementation that is merely believed complete.
- **Linked scope** to FR-WEB-004, FR-WEB-005, FR-WEB-006, FR-WEB-007, FR-WEB-008, FR-WEB-009, FR-WEB-010, FR-WEB-011, FR-WEB-012, FR-WEB-013, FR-WEB-014, FR-WEB-015, TR-WEB-ARCH-004, TR-WEB-AUDIT-014, TR-WEB-CATALOG-005, TR-WEB-CRITERIA-007, TR-WEB-DIAGRAM-013, TR-WEB-DOCS-011, TR-WEB-ID-006, TR-WEB-LAYER-009, TR-WEB-OPS-015, TR-WEB-QUALITY-016, TR-WEB-RECOVERY-010, TR-WEB-SHELL-004, TR-WEB-TRACE-008, TR-WEB-USECASE-012, TEST-WEB-004, TEST-WEB-005, TEST-WEB-006, TEST-WEB-007, TEST-WEB-008, TEST-WEB-009, TEST-WEB-010, TEST-WEB-011, TEST-WEB-012, TEST-WEB-013, TEST-WEB-014, TEST-WEB-015. Use cases: 10230, 10231, 10232, 10233, 10234, 10235, 10236. Cumulative group order: Requirements.P0.Gates, Requirements.P1.Foundation, Requirements.P2.Shell, Requirements.P3.Catalog, Requirements.P4.Traceability, Requirements.P5.Layers, Requirements.P6.Recovery, Requirements.P7.Documents, Requirements.P8.UseCases, Requirements.P9.Diagrams, Requirements.P10.Audit, Requirements.P11.CrossHost, Requirements.P12.Closure.
- **Unresolved typed relationships.** Input: All applicable prior gates, current workspace evidence and unchanged local packaging authority. Output: Reconciled trace/C4/doc evidence, local package verification, handoff, rollback and retrospective.
- **Linked deliverables.**
  - Full FR→TR→TEST→AC→UC→code→test evidence.
  - XML documentation and dated change-log entries with canonical IDs, what changed, and why; no new CS1591 warnings.
  - Structurizr proposed elements promoted to current only where verified.
  - C4 diagrams, architecture README, operator configuration, audit-dependency status, migration notes, rollback notes, and package notes updated.
  - Local package build for `mcp-web` by invoking the repository NUKE project's already-existing packaging targets unchanged; Windows and Linux payload inspection and generic-launcher validation.
  - Matching hostile-validator Markdown and JSON receipts with AGREE.
  - Retrospective and durable follow-up TODOs for legitimately deferred work.
  - Release handoff. NuGet publish, production deployment, and Omarchy global installation require explicit release authorization.
- **Linked exit.**
  - Hostile validator issues AGREE receipts.
  - Every completed phase has evidence.
  - Blocked live-audit scope remains explicitly blocked if D03 is absent.
  - `PLAN-WEBREQS-001` is marked done only when no required scope remains.
  - Release action is handed to the operator without assuming publish authority.
- `GREEN and refactor` correct only evidence, docs, packaging metadata, or defects exposed by full validation; any behavioral defect returns to the owning feature phase and repeats its TDD cycle.
- `Coverage` no regression from prior thresholds, 100% traceability and approved-asset evidence, and the full-unit outcome required by D11.
- `Gate` `Requirements.P12.Closure`, every prior group, full unit and integration scopes, local package validation, configuration, traceability, architecture, XML documentation, and hostile validation.
- `Rollback` retain the last known-good package and additive compatibility boundary; release is not performed during planning or automatically during closure.
- **Carried verification-only scope.** Confirm final evidence and return discovered product changes to the owning phase.

## Verification

- One YAML mapping and duplicate-key rejection, with the ledger and matching unmodified schema beside it.
- The schema rejects the draft because all 13 default slices lack an authoritative typed identity. An in-memory structural probe using synthetic values at those paths passed. The persisted draft has no synthetic identities.
- Phase, gate, artifact and catalog references and declared gate ordering were checked. Typed execution ordering, artifact producers and consumers, full acceptance readiness and live state parity await exact identities and scope evidence.

The migration trial findings are recorded in [McpServer PR #91](https://github.com/sharpninja/McpServer/pull/91#issuecomment-7222189060).

## TODO provisioning proposal for operator approval

This section supersedes the earlier native Task Group lookup as the migration path. The operator confirmed native Task Groups are unimplemented. Use ordinary TODOs as the v0.8 slice identities. Read the [pinned PR #91 provisioning guide](https://github.com/sharpninja/McpServer/blob/eb0e0db43437090516fa85ecc8e35008ed14379b/skills/qbrain-plan-migration/references/todo-provisioning.md) at commit `eb0e0db43437090516fa85ecc8e35008ed14379b`, file blob `02fbd9232ad4978a904ff5ef02ea77897cd8531e`.

- **Workspace and ownership.** Reconciled `F:/GitHub/McpServerManager` on `PAYTON-LEGION2`. The exact umbrella read `req-20261127T154606Z-6edb` matched `PLAN-WEBREQS-001`, its source path, all 13 charter bodies and their sequence at `15537b2a2f61213f23020aa9ad84ddc97fdfaa52`. The umbrella remains open. The first two legacy rows are recorded done and the other 11 are open. Every new candidate carries a plan/phase binding marker and immutable source anchor in its description. The umbrella owns scope and is absent from `dependsOn`.
- **Search and collisions.** Workspace query `req-20261127T154611Z-b27a` returned 64 of 64 records. Exact reads excluded `PLAN-REQSDESKTOP-001` (Desktop scope), `TEST-INT-006` (TODO analysis tests), `PLAN-WEBCHAT-001` (QuadBrain chat), and `PLAN-WEB-003` (portable launcher/package baseline). There were no matching FR/TR links on another workspace TODO. All 13 proposed IDs returned explicit not-found on exact workspace-scoped reads. Recheck each exact ID immediately before its approved create.
- **Disposition.** 0 reusable, 13 create proposals, 0 identity conflicts or ambiguous matches, 0 created, and 13 bindings pending approval and live readback. Phase 10 provisioning can record the unavailable-state work; D03 still blocks live-audit implementation. Use the existing `workflow.todo.create` route for the approved fields and read the result back by exact ID before binding. A timeout requires an exact-ID read before any retry.
- **Canonical links and boundaries.** Effective read `req-20261127T154732Z-d84f` verified 12 FRs, 14 TRs and 12 TESTs, 62 criteria, four satisfied flags, and all charter IDs in this workspace. All seven current use cases `10230`–`10236` are version 1 and Draft, with 28 Basic steps. The six manifest sequences still have zero verified stable frame/branch markers. D12 excludes Director implementation, migration, parity and review. D11 applies to the plan's full repository unit gate only, with the six exact approved skips and reason, zero failures and zero other skips. Targeted and cumulative groups require zero skips. No gate promotion follows from the historical HV scores or the acceptance flags.
- **Governance.** All proposed TODOs use the umbrella's `Web` section and `high` priority. The payloads omit completion flags and copied implementation tasks. Phase 0 and 1 historical receipts remain authoritative for their original revisions. An open new TODO may block downstream execution through `dependsOn` until its own evidence is reconciled through an authorized action. Approval of the creates would authorize provisioning and readback, with phase execution and completion changes separately gated.
- **Verification.** The on-disk draft parses as one mapping and rejects the nested duplicate-key fixture. Its companion schema rejects the missing `delivery.phases[0..12].defaultSlice.sliceRef` paths. A memory-only probe with the 13 proposed TODO IDs, 15 planned output versions and 126 artifact edges passed the exact companion schema. Workspace, phase, dependency and artifact references resolved in the proposal. All 20 TODO dependency edges refer to earlier producer charters and are acyclic. The probe is structural evidence only, and all proposed versions and bindings remain deferred.

| Charter and source | Disposition | TODO ID | Ownership evidence | Proposed direct prerequisites | Pending artifact edges |
| --- | --- | --- | --- | --- | --- | --- |
| `PHASE-WEBREQS-000` [lines 158–224](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L158-L224) | Create, approval pending | `SLICE-WEBREQS-000` | Umbrella row 0; exact plan marker in payload below. | None | 5 consumes; produces `WEBREQS-P00-GATES-001`. |
| `PHASE-WEBREQS-001` [lines 225–291](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L225-L291) | Create, approval pending | `SLICE-WEBREQS-001` | Umbrella row 1; exact plan marker in payload below. | `SLICE-WEBREQS-000` | 6 consumes; produces `WEBREQS-P01-FOUNDATION-001`. |
| `PHASE-WEBREQS-002` [lines 292–329](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L292-L329) | Create, approval pending | `SLICE-WEBREQS-002` | Umbrella row 2; exact plan marker in payload below. | `SLICE-WEBREQS-001` | 9 consumes; produces `WEBREQS-P02-SHELL-001`. |
| `PHASE-WEBREQS-003` [lines 330–370](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L330-L370) | Create, approval pending | `SLICE-WEBREQS-003` | Umbrella row 3; exact plan marker in payload below. | `SLICE-WEBREQS-002` | 8 consumes; produces `WEBREQS-P03-CATALOG-001`. |
| `PHASE-WEBREQS-004` [lines 371–406](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L371-L406) | Create, approval pending | `SLICE-WEBREQS-004` | Umbrella row 4; exact plan marker in payload below. | `SLICE-WEBREQS-003` | 8 consumes; produces `WEBREQS-P04-TRACE-001`. |
| `PHASE-WEBREQS-005` [lines 407–442](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L407-L442) | Create, approval pending | `SLICE-WEBREQS-005` | Umbrella row 5; exact plan marker in payload below. | `SLICE-WEBREQS-003` | 8 consumes; produces `WEBREQS-P05-LAYERS-001`. |
| `PHASE-WEBREQS-006` [lines 443–479](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L443-L479) | Create, approval pending | `SLICE-WEBREQS-006` | Umbrella row 6; exact plan marker in payload below. | `SLICE-WEBREQS-003` | 8 consumes; produces `WEBREQS-P06-RECOVERY-001`. |
| `PHASE-WEBREQS-007` [lines 480–516](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L480-L516) | Create, approval pending | `SLICE-WEBREQS-007` | Umbrella row 7; exact plan marker in payload below. | `SLICE-WEBREQS-002` | 8 consumes; produces `WEBREQS-P07-DOCUMENTS-001`. |
| `PHASE-WEBREQS-008` [lines 517–553](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L517-L553) | Create, approval pending | `SLICE-WEBREQS-008` | Umbrella row 8; exact plan marker in payload below. | `SLICE-WEBREQS-002` | 8 consumes; produces `WEBREQS-P08-USECASES-001`. |
| `PHASE-WEBREQS-009` [lines 554–589](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L554-L589) | Create, approval pending | `SLICE-WEBREQS-009` | Umbrella row 9; exact plan marker in payload below. | `SLICE-WEBREQS-008` | 8 consumes; produces `WEBREQS-P09-DIAGRAMS-001`. |
| `PHASE-WEBREQS-010` [lines 590–631](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L590-L631) | Create, approval pending | `SLICE-WEBREQS-010` | Umbrella row 10; exact plan marker in payload below. | `SLICE-WEBREQS-002` | 8 consumes; produces `WEBREQS-P10-AUDIT-UNAVAILABLE-001`. |
| `PHASE-WEBREQS-011` [lines 632–667](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L632-L667) | Create, approval pending | `SLICE-WEBREQS-011` | Umbrella row 11; exact plan marker in payload below. | `SLICE-WEBREQS-002`, `SLICE-WEBREQS-003`, `SLICE-WEBREQS-004`, `SLICE-WEBREQS-005`, `SLICE-WEBREQS-006`, `SLICE-WEBREQS-007`, `SLICE-WEBREQS-008`, `SLICE-WEBREQS-009`, `SLICE-WEBREQS-010` | 19 consumes; produces `WEBREQS-P11-CROSSHOST-001`. |
| `PHASE-WEBREQS-012` [lines 668–704](https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L668-L704) | Create, approval pending | `SLICE-WEBREQS-012` | Umbrella row 12; exact plan marker in payload below. | `SLICE-WEBREQS-011` | 8 consumes; produces `WEBREQS-P12-HANDOFF-001`, `WEBREQS-C4-CLOSEOUT-001`, `WEBREQS-ARCHITECTURE-CLOSEOUT-001`. |

### Prerequisite rationale

- **SLICE-WEBREQS-000** No predecessor charter. Use the pinned starting catalog, legacy charter, C4 inputs and existing packaging authority.
- **SLICE-WEBREQS-001** Phase 0 supplies the isolated NUKE targets and validated baseline needed by the Phase 1 mock and binding lanes.
- **SLICE-WEBREQS-002** Phase 1 supplies shared CQRS contracts, scoped registration and ViewModel foundations.
- **SLICE-WEBREQS-003** Phase 2 supplies workspace and route context, invalidation and shared UI states.
- **SLICE-WEBREQS-004** Phase 3 supplies catalog/detail navigation and criteria evidence paths used by the matrix. Existing QBrain Realizes and diagram data provide coverage inputs independently of the Phase 8 and 9 UI.
- **SLICE-WEBREQS-005** Phase 3 supplies the requirement editor that must share Phase 5 layer selectors and validate scope keys under AC-WEB-009-03.
- **SLICE-WEBREQS-006** Phase 3 supplies the routine catalog editor linked by the recovery UI under AC-WEB-010-01. Phase 5 UI is outside this dependency because recovery excludes scope fields under AC-WEB-010-05.
- **SLICE-WEBREQS-007** Phase 2 supplies workspace context and routing. The common direct-mutation boundary comes from Phase 1. Documents do not need Phase 6 recovery UI.
- **SLICE-WEBREQS-008** Phase 2 supplies workspace context and routes. Use Phase 1 use-case contracts and native QBrain Realizes and coverage APIs independently of the Phase 4 matrix UI.
- **SLICE-WEBREQS-009** Phase 8 supplies persisted use-case identity, aggregate scope, ordered flows and steps.
- **SLICE-WEBREQS-010** Phase 2 supplies the shared workspace shell and unavailable state. D03 independently blocks live audit and its correlation work.
- **SLICE-WEBREQS-011** Phases 2 through 10 each supply behavior exercised in cross-host validation, including Phase 10's unavailable-only behavior. Phase 0 gates and Phase 1 registrations are upstream.
- **SLICE-WEBREQS-012** Phase 11 supplies cross-host and packaged-smoke evidence for the exact candidate. Prior receipts remain required. The existing repository targets retain local packaging authority.

Later phase regression suites still include the earlier Requirements groups required by the source plan. Those test obligations do not put all earlier TODOs in every `dependsOn` list. Typed artifact edges below preserve the actual version inputs. Planned outputs require their own version and gate receipts before they are available to consumers.

### Exact TODO create payloads

The workspace and named fields below are the complete create proposal. Each payload is ordinary, stays open, and omits the empty prerequisite field where there is no required predecessor.

```yaml
workspacePath: F:/GitHub/McpServerManager
creates:
  - id: SLICE-WEBREQS-000
    title: Governance, quality-gate bootstrap, and baseline
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-000 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L158-L224'
      - 'Charter: Phase 0 - Create the secondary Requirements NUKE quality-gate project and launchers, pin Structurizr, close the decision register, and capture baseline without modifying the repository NUKE project.'
      - Isolated Requirements NUKE project and launchers, deterministic groups, C4 tooling pin, and governance/baseline receipts. Preserve existing repository NUKE sources. The Phase 0 legacy completion and original receipts remain historical.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements: []
    technicalRequirements:
      - TR-WEB-ARCH-004
      - TR-WEB-QUALITY-016
  - id: SLICE-WEBREQS-001
    title: Host-neutral contracts, ports, CQRS, reusable state, and compatibility
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-001 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L225-L291'
      - 'Charter: Phase 1 - Add host-neutral contracts, segregated ports, CQRS foundations, reusable state, and compatibility boundary.'
      - Host-neutral contracts, segregated ports, CQRS and ViewModels, scoped Web and Hybrid registration and one compatibility bridge. Director is excluded. The Phase 1 legacy completion and original receipts remain historical.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-004
      - FR-WEB-005
      - FR-WEB-006
      - FR-WEB-007
      - FR-WEB-008
      - FR-WEB-009
      - FR-WEB-010
      - FR-WEB-011
      - FR-WEB-012
      - FR-WEB-013
      - FR-WEB-014
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-ARCH-004
      - TR-WEB-QUALITY-016
    dependsOn:
      - SLICE-WEBREQS-000
  - id: SLICE-WEBREQS-002
    title: Requirements shell, overview, workspace scope, and operational states
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-002 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L292-L329'
      - 'Charter: Phase 2 - Implement Requirements shell, overview, workspace invalidation, and operational states.'
      - Shared Requirements navigation and shell, workspace invalidation, QBrain-sourced overview and permission-aware operational states. Use case 10236 operational-health portion only.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-004
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-SHELL-004
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-001
  - id: SLICE-WEBREQS-003
    title: Catalog, editor, Markdown, acceptance criteria, CRUD, batch, delete, and blank ID
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-003 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L330-L370'
      - 'Charter: Phase 3 - Implement catalog, editor, raw and rendered Markdown, acceptance criteria, CRUD batch delete, and QuadBrain blank-ID flow.'
      - Catalog, criterion and safe Markdown editing, native CRUD/batch/delete, and QuadBrain blank-ID candidate flow with D08 collision check and operator confirmation.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-005
      - FR-WEB-006
      - FR-WEB-007
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-CATALOG-005
      - TR-WEB-ID-006
      - TR-WEB-CRITERIA-007
    dependsOn:
      - SLICE-WEBREQS-002
  - id: SLICE-WEBREQS-004
    title: Traceability, coverage, and supported gap repair
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-004 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L371-L406'
      - 'Charter: Phase 4 - Implement traceability, coverage, and supported gap repair.'
      - Traceability and coverage matrix, stable navigation/filter context, and supported QBrain mapping and Realizes gap repair with authoritative refresh.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-008
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-TRACE-008
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-003
  - id: SLICE-WEBREQS-005
    title: Layers, current-layer selection, and effective requirements
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-005 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L407-L442'
      - 'Charter: Phase 5 - Implement requirement layers, current-layer selection, and effective-set inspection.'
      - Layer list/create/update, immutable keys and order, workspace current-layer selection, requirement-editor scope validation and effective-set inspection.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-009
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-LAYER-009
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-003
  - id: SLICE-WEBREQS-006
    title: Exceptional recovery
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-006 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L443-L479'
      - 'Charter: Phase 6 - Implement exceptional recovery plan, apply, replay, conflict, and lookup.'
      - Exceptional recovery payload editing for supported fields, exact hash and idempotency key, reviewed dry run, atomic apply, replay, conflict and run lookup.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-010
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-RECOVERY-010
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-003
  - id: SLICE-WEBREQS-007
    title: Requirements document ingest and generation
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-007 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L480-L516'
      - 'Charter: Phase 7 - Implement document ingest, generation, and approved transfer behavior.'
      - Requirements Markdown/wiki ingest with direct-apply confirmation and typed results, plus response-native content or export metadata generation under D04.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-011
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-DOCS-011
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-002
  - id: SLICE-WEBREQS-008
    title: Use-case aggregates, lifecycle, products, Realizes, and coverage
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-008 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L517-L553'
      - 'Charter: Phase 8 - Implement use-case aggregates, lifecycle, products, Realizes links, and coverage.'
      - Use-case aggregates, actors, flows, steps, lifecycle, products, Realizes links and QBrain coverage.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-012
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-USECASE-012
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-002
  - id: SLICE-WEBREQS-009
    title: Persisted graph authoring and generated diagrams
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-009 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L554-L589'
      - 'Charter: Phase 9 - Implement persisted use-case graph authoring and generated diagrams.'
      - Persisted schema-v1 graph editing and Mermaid, PlantUML and sequence rendering. Preserve QBrain-owned graph staleness and unsaved protection.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-013
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-DIAGRAM-013
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-008
  - id: SLICE-WEBREQS-010
    title: Audit dependency and authoritative unavailable behavior
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-010 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L590-L631'
      - 'Charter: Phase 10 - Implement authoritative audit unavailable behavior and integrate the durable QBrain audit contract when available.'
      - Explicit authoritative-unavailable audit behavior under D03. Live query, paging, retention, authorization, redaction and correlation stay blocked until the approved QBrain contract exists.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-014
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-AUDIT-014
      - TR-WEB-OPS-015
    dependsOn:
      - SLICE-WEBREQS-002
  - id: SLICE-WEBREQS-011
    title: Web and Hybrid integration, visual and accessibility validation, and smoke
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-011 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L632-L667'
      - 'Charter: Phase 11 - Complete Web and Hybrid cross-host integration, aiUnit visual and accessibility validation, and Windows and Linux smoke tests.'
      - Web and Hybrid scoped registration and journeys, aiUnit and accessibility, Windows Hybrid and Linux Web packaged smoke. Host-specific wiring only as allowed by the charter. Retain D03 scope.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-004
      - FR-WEB-005
      - FR-WEB-006
      - FR-WEB-007
      - FR-WEB-008
      - FR-WEB-009
      - FR-WEB-010
      - FR-WEB-011
      - FR-WEB-012
      - FR-WEB-013
      - FR-WEB-014
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-ARCH-004
      - TR-WEB-AUDIT-014
      - TR-WEB-CATALOG-005
      - TR-WEB-CRITERIA-007
      - TR-WEB-DIAGRAM-013
      - TR-WEB-DOCS-011
      - TR-WEB-ID-006
      - TR-WEB-LAYER-009
      - TR-WEB-OPS-015
      - TR-WEB-QUALITY-016
      - TR-WEB-RECOVERY-010
      - TR-WEB-SHELL-004
      - TR-WEB-TRACE-008
      - TR-WEB-USECASE-012
    dependsOn:
      - SLICE-WEBREQS-002
      - SLICE-WEBREQS-003
      - SLICE-WEBREQS-004
      - SLICE-WEBREQS-005
      - SLICE-WEBREQS-006
      - SLICE-WEBREQS-007
      - SLICE-WEBREQS-008
      - SLICE-WEBREQS-009
      - SLICE-WEBREQS-010
  - id: SLICE-WEBREQS-012
    title: Closure, documentation, packaging handoff, and retrospective
    section: Web
    priority: high
    description:
      - 'QBrain plan binding: PLAN-WEBREQS-001 | PHASE-WEBREQS-012 | inline-default'
      - 'Source: https://github.com/sharpninja/McpServerManager/blob/15537b2a2f61213f23020aa9ad84ddc97fdfaa52/docs/architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md#L668-L704'
      - 'Charter: Phase 12 - Complete traceability, C4 current-state promotion, hostile validation, unchanged repository-package target validation, release handoff, and retrospective.'
      - Verification and closeout only. Reconcile trace and current-state C4, docs, existing local package verification, rollback and operator handoff. Return behavioral defects to the owning slice. Release requires separate authorization.
      - Provisioning records scope only. Phase execution requires its own authorization and gate evidence.
    functionalRequirements:
      - FR-WEB-004
      - FR-WEB-005
      - FR-WEB-006
      - FR-WEB-007
      - FR-WEB-008
      - FR-WEB-009
      - FR-WEB-010
      - FR-WEB-011
      - FR-WEB-012
      - FR-WEB-013
      - FR-WEB-014
      - FR-WEB-015
    technicalRequirements:
      - TR-WEB-ARCH-004
      - TR-WEB-AUDIT-014
      - TR-WEB-CATALOG-005
      - TR-WEB-CRITERIA-007
      - TR-WEB-DIAGRAM-013
      - TR-WEB-DOCS-011
      - TR-WEB-ID-006
      - TR-WEB-LAYER-009
      - TR-WEB-OPS-015
      - TR-WEB-QUALITY-016
      - TR-WEB-RECOVERY-010
      - TR-WEB-SHELL-004
      - TR-WEB-TRACE-008
      - TR-WEB-USECASE-012
    dependsOn:
      - SLICE-WEBREQS-011
```

### Deferred version registrations and typed edge inputs

Register these proposed output versions and bind edges only after exact TODO readback. Each planned TODO ID below identifies a proposed owner in this ledger. Pending output versions need their own material artifact and gate evidence before execution can consume them.

```yaml
proposedOutputVersions:
  - artifactId: ART-WEBREQS-P00-GATES-001
    artifactVersionId: WEBREQS-P00-GATES-001
    kind: test
    sourceRef: build-requirements/Requirements.Build.csproj
    producer: SLICE-WEBREQS-000
    gateId: phase-00-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P01-FOUNDATION-001
    artifactVersionId: WEBREQS-P01-FOUNDATION-001
    kind: code
    sourceRef: src/McpServerManager.UI.Core/Requirements/
    producer: SLICE-WEBREQS-001
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P02-SHELL-001
    artifactVersionId: WEBREQS-P02-SHELL-001
    kind: code
    sourceRef: PHASE-WEBREQS-002 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-002
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P03-CATALOG-001
    artifactVersionId: WEBREQS-P03-CATALOG-001
    kind: code
    sourceRef: PHASE-WEBREQS-003 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-003
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P04-TRACE-001
    artifactVersionId: WEBREQS-P04-TRACE-001
    kind: code
    sourceRef: PHASE-WEBREQS-004 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-004
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P05-LAYERS-001
    artifactVersionId: WEBREQS-P05-LAYERS-001
    kind: code
    sourceRef: PHASE-WEBREQS-005 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-005
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P06-RECOVERY-001
    artifactVersionId: WEBREQS-P06-RECOVERY-001
    kind: code
    sourceRef: PHASE-WEBREQS-006 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-006
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P07-DOCUMENTS-001
    artifactVersionId: WEBREQS-P07-DOCUMENTS-001
    kind: code
    sourceRef: PHASE-WEBREQS-007 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-007
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P08-USECASES-001
    artifactVersionId: WEBREQS-P08-USECASES-001
    kind: code
    sourceRef: PHASE-WEBREQS-008 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-008
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P09-DIAGRAMS-001
    artifactVersionId: WEBREQS-P09-DIAGRAMS-001
    kind: code
    sourceRef: PHASE-WEBREQS-009 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-009
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P10-AUDIT-UNAVAILABLE-001
    artifactVersionId: WEBREQS-P10-AUDIT-UNAVAILABLE-001
    kind: code
    sourceRef: PHASE-WEBREQS-010 charter output (exact revision and receipt due at implementation-exit)
    producer: SLICE-WEBREQS-010
    gateId: implementation-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P11-CROSSHOST-001
    artifactVersionId: WEBREQS-P11-CROSSHOST-001
    kind: evidence
    sourceRef: PHASE-WEBREQS-011 charter output (exact revision and receipt due at phase-11-exit)
    producer: SLICE-WEBREQS-011
    gateId: phase-11-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-P12-HANDOFF-001
    artifactVersionId: WEBREQS-P12-HANDOFF-001
    kind: evidence
    sourceRef: PHASE-WEBREQS-012 charter output (exact revision and receipt due at phase-12-exit)
    producer: SLICE-WEBREQS-012
    gateId: phase-12-exit
    supersedesVersionId:
  - artifactId: ART-WEBREQS-C4-001
    artifactVersionId: WEBREQS-C4-CLOSEOUT-001
    kind: c4-model
    sourceRef: docs/architecture/mcp-web/structurizr/workspace.dsl
    producer: SLICE-WEBREQS-012
    gateId: phase-12-exit
    supersedesVersionId: WEBREQS-C4-BASELINE-001
  - artifactId: ART-WEBREQS-ARCHITECTURE-001
    artifactVersionId: WEBREQS-ARCHITECTURE-CLOSEOUT-001
    kind: architecture
    sourceRef: docs/architecture/mcp-web/README.md
    producer: SLICE-WEBREQS-012
    gateId: phase-12-exit
    supersedesVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
pendingEdgesByPhase:
  - phaseId: PHASE-WEBREQS-000
    plannedTodoId: SLICE-WEBREQS-000
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact architecture baseline.
      - artifactVersionId: WEBREQS-C4-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact C4 model and required views.
      - artifactVersionId: WEBREQS-PACKAGE-CONFIG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the unchanged repository packaging authority.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: produces
        gateId: phase-00-exit
        purpose: Isolated Requirements NUKE project and launchers, deterministic groups, C4 tooling pin, and governance/baseline receipts. Preserve existing repository NUKE sources. The Phase 0 legacy completion and original receipts remain historical.
  - phaseId: PHASE-WEBREQS-001
    plannedTodoId: SLICE-WEBREQS-001
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact architecture baseline.
      - artifactVersionId: WEBREQS-C4-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact C4 model and required views.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: produces
        gateId: implementation-exit
        purpose: Host-neutral contracts, segregated ports, CQRS and ViewModels, scoped Web and Hybrid registration and one compatibility bridge. Director is excluded. The Phase 1 legacy completion and original receipts remain historical.
  - phaseId: PHASE-WEBREQS-002
    plannedTodoId: SLICE-WEBREQS-002
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact architecture baseline.
      - artifactVersionId: WEBREQS-C4-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact C4 model and required views.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: produces
        gateId: implementation-exit
        purpose: Shared Requirements navigation and shell, workspace invalidation, QBrain-sourced overview and permission-aware operational states. Use case 10236 operational-health portion only.
  - phaseId: PHASE-WEBREQS-003
    plannedTodoId: SLICE-WEBREQS-003
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 2 supplies workspace and route context, invalidation and shared UI states.
      - artifactVersionId: WEBREQS-P03-CATALOG-001
        relationship: produces
        gateId: implementation-exit
        purpose: Catalog, criterion and safe Markdown editing, native CRUD/batch/delete, and QuadBrain blank-ID candidate flow with D08 collision check and operator confirmation.
  - phaseId: PHASE-WEBREQS-004
    plannedTodoId: SLICE-WEBREQS-004
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P03-CATALOG-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 3 supplies catalog/detail navigation and criteria evidence paths used by the matrix. Existing QBrain Realizes and diagram data provide coverage inputs independently of the Phase 8 and 9 UI.
      - artifactVersionId: WEBREQS-P04-TRACE-001
        relationship: produces
        gateId: implementation-exit
        purpose: Traceability and coverage matrix, stable navigation/filter context, and supported QBrain mapping and Realizes gap repair with authoritative refresh.
  - phaseId: PHASE-WEBREQS-005
    plannedTodoId: SLICE-WEBREQS-005
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P03-CATALOG-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 3 supplies the requirement editor that must share Phase 5 layer selectors and validate scope keys under AC-WEB-009-03.
      - artifactVersionId: WEBREQS-P05-LAYERS-001
        relationship: produces
        gateId: implementation-exit
        purpose: Layer list/create/update, immutable keys and order, workspace current-layer selection, requirement-editor scope validation and effective-set inspection.
  - phaseId: PHASE-WEBREQS-006
    plannedTodoId: SLICE-WEBREQS-006
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P03-CATALOG-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 3 supplies the routine catalog editor linked by the recovery UI under AC-WEB-010-01. Phase 5 UI is outside this dependency because recovery excludes scope fields under AC-WEB-010-05.
      - artifactVersionId: WEBREQS-P06-RECOVERY-001
        relationship: produces
        gateId: implementation-exit
        purpose: Exceptional recovery payload editing for supported fields, exact hash and idempotency key, reviewed dry run, atomic apply, replay, conflict and run lookup.
  - phaseId: PHASE-WEBREQS-007
    plannedTodoId: SLICE-WEBREQS-007
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 2 supplies workspace context and routing. The common direct-mutation boundary comes from Phase 1. Documents do not need Phase 6 recovery UI.
      - artifactVersionId: WEBREQS-P07-DOCUMENTS-001
        relationship: produces
        gateId: implementation-exit
        purpose: Requirements Markdown/wiki ingest with direct-apply confirmation and typed results, plus response-native content or export metadata generation under D04.
  - phaseId: PHASE-WEBREQS-008
    plannedTodoId: SLICE-WEBREQS-008
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 2 supplies workspace context and routes. Use Phase 1 use-case contracts and native QBrain Realizes and coverage APIs independently of the Phase 4 matrix UI.
      - artifactVersionId: WEBREQS-P08-USECASES-001
        relationship: produces
        gateId: implementation-exit
        purpose: Use-case aggregates, actors, flows, steps, lifecycle, products, Realizes links and QBrain coverage.
  - phaseId: PHASE-WEBREQS-009
    plannedTodoId: SLICE-WEBREQS-009
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P08-USECASES-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 8 supplies persisted use-case identity, aggregate scope, ordered flows and steps.
      - artifactVersionId: WEBREQS-P09-DIAGRAMS-001
        relationship: produces
        gateId: implementation-exit
        purpose: Persisted schema-v1 graph editing and Mermaid, PlantUML and sequence rendering. Preserve QBrain-owned graph staleness and unsaved protection.
  - phaseId: PHASE-WEBREQS-010
    plannedTodoId: SLICE-WEBREQS-010
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: consumes
        gateId: execution-entry
        purpose: Phase 2 supplies the shared workspace shell and unavailable state. D03 independently blocks live audit and its correlation work.
      - artifactVersionId: WEBREQS-P10-AUDIT-UNAVAILABLE-001
        relationship: produces
        gateId: implementation-exit
        purpose: Explicit authoritative-unavailable audit behavior under D03. Live query, paging, retention, authorization, redaction and correlation stay blocked until the approved QBrain contract exists.
  - phaseId: PHASE-WEBREQS-011
    plannedTodoId: SLICE-WEBREQS-011
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact architecture baseline.
      - artifactVersionId: WEBREQS-C4-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the exact C4 model and required views.
      - artifactVersionId: WEBREQS-PACKAGE-CONFIG-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use the unchanged repository packaging authority.
      - artifactVersionId: WEBREQS-GROUPS-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve scoped and cumulative test inventory.
      - artifactVersionId: WEBREQS-P00-GATES-001
        relationship: consumes
        gateId: mocks-validated
        purpose: Run scoped mock validation through the isolated Requirements gates.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P01-FOUNDATION-001
        relationship: consumes
        gateId: execution-entry
        purpose: Use shared contracts and scoped registrations.
      - artifactVersionId: WEBREQS-P02-SHELL-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P03-CATALOG-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P04-TRACE-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P05-LAYERS-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P06-RECOVERY-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P07-DOCUMENTS-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P08-USECASES-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P09-DIAGRAMS-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P10-AUDIT-UNAVAILABLE-001
        relationship: consumes
        gateId: execution-entry
        purpose: Consume production-bound feature behavior for both host lanes.
      - artifactVersionId: WEBREQS-P11-CROSSHOST-001
        relationship: produces
        gateId: phase-11-exit
        purpose: Web and Hybrid scoped registration and journeys, aiUnit and accessibility, Windows Hybrid and Linux Web packaged smoke. Host-specific wiring only as allowed by the charter. Retain D03 scope.
  - phaseId: PHASE-WEBREQS-012
    plannedTodoId: SLICE-WEBREQS-012
    pendingEdges:
      - artifactVersionId: WEBREQS-LEGACY-PLAN-BASELINE-001
        relationship: consumes
        gateId: slice-entry
        purpose: Resolve the pinned charter, phase scope, and D01 through D12.
      - artifactVersionId: WEBREQS-CATALOG-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Reconcile scoped traceability against live canonical QBrain records and the pinned projection.
      - artifactVersionId: WEBREQS-ARCHITECTURE-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Use the exact architecture baseline.
      - artifactVersionId: WEBREQS-C4-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Use the exact C4 model and required views.
      - artifactVersionId: WEBREQS-PACKAGE-CONFIG-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Use the unchanged repository packaging authority.
      - artifactVersionId: WEBREQS-WIREFRAMES-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Use approved applicable SVG states and verify their trace.
      - artifactVersionId: WEBREQS-STORYBOARD-BASELINE-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Resolve the baseline storyboard scope and require frame and branch evidence at applicable readiness checks.
      - artifactVersionId: WEBREQS-P11-CROSSHOST-001
        relationship: consumes
        gateId: phase-12-exit
        purpose: Phase 11 supplies cross-host and packaged-smoke evidence for the exact candidate. Prior receipts remain required. The existing repository targets retain local packaging authority.
      - artifactVersionId: WEBREQS-P12-HANDOFF-001
        relationship: produces
        gateId: phase-12-exit
        purpose: Verification and closeout only. Reconcile trace and current-state C4, docs, existing local package verification, rollback and operator handoff. Return behavioral defects to the owning slice. Release requires separate authorization.
      - artifactVersionId: WEBREQS-C4-CLOSEOUT-001
        relationship: produces
        gateId: phase-12-exit
        purpose: Verification and closeout only. Reconcile trace and current-state C4, docs, existing local package verification, rollback and operator handoff. Return behavioral defects to the owning slice. Release requires separate authorization.
      - artifactVersionId: WEBREQS-ARCHITECTURE-CLOSEOUT-001
        relationship: produces
        gateId: phase-12-exit
        purpose: Verification and closeout only. Reconcile trace and current-state C4, docs, existing local package verification, rollback and operator handoff. Return behavioral defects to the owning slice. Release requires separate authorization.
```

## Provisioned bindings and validation

Operator approved all 13 exact TODO payloads in the preceding proposal. The approved ledger SHA-256 was `27E300F5539AD49E5E3116702FCC9DE5DB7E8AF97C2CEB0EA408CD1FA3B61873`. Provisioning ran on `PAYTON-LEGION2` in `F:/GitHub/McpServerManager` through the installed QBrain TODO operations.

**Result.** 13 created and read back, 0 reused, 0 binding blockers. All 13 new records are open. The post-create workspace query `req-20261127T160230Z-bc97` returned 77 records, including the same 64 prior IDs and statuses. Exact umbrella read `req-20261127T160227Z-c210` still reports the umbrella open, with the same 13 legacy row flags. Historical completion and evidence stay with their recorded scope and revision.

| Verified slice TODO | Create request | Exact readback request |
| --- | --- | --- |
| `SLICE-WEBREQS-000` | `req-20261127T160009Z-3986` | `req-20261127T160011Z-153a` |
| `SLICE-WEBREQS-001` | `req-20261127T160024Z-fc14` | `req-20261127T160027Z-ce29` |
| `SLICE-WEBREQS-002` | `req-20261127T160031Z-be4d` | `req-20261127T160033Z-3bdc` |
| `SLICE-WEBREQS-003` | `req-20261127T160038Z-4e95` | `req-20261127T160040Z-1600` |
| `SLICE-WEBREQS-004` | `req-20261127T160044Z-3363` | `req-20261127T160046Z-0c38` |
| `SLICE-WEBREQS-005` | `req-20261127T160103Z-32f0` | `req-20261127T160106Z-6760` |
| `SLICE-WEBREQS-006` | `req-20261127T160111Z-c92e` | `req-20261127T160114Z-3234` |
| `SLICE-WEBREQS-007` | `req-20261127T160118Z-50b8` | `req-20261127T160121Z-4ea8` |
| `SLICE-WEBREQS-008` | `req-20261127T160125Z-9fb9` | `req-20261127T160128Z-4f82` |
| `SLICE-WEBREQS-009` | `req-20261127T160140Z-3b8a` | `req-20261127T160143Z-54ff` |
| `SLICE-WEBREQS-010` | `req-20261127T160147Z-7ed1` | `req-20261127T160150Z-ca7f` |
| `SLICE-WEBREQS-011` | `req-20261127T160154Z-6a2d` | `req-20261127T160157Z-46f1` |
| `SLICE-WEBREQS-012` | `req-20261127T160201Z-a9f4` | `req-20261127T160205Z-de58` |

Each exact-ID readback matched the approved title, section, priority, ownership and source-anchor description, FR/TR links and prerequisites, with open status and an empty implementation checklist. Each record was confirmed absent before its create. The umbrella is absent from all prerequisite lists.

**Structural validation.** The [saved v0.8 YAML](PLAN-WEBREQS-001.migration-draft.yaml), SHA-256 `5B38CCE1A674CE016E0E245B0FA0E0F6730E6E19CF980950AFB1F209B6277608`, parses as one mapping and rejects a nested duplicate-key test fixture. The [matching JSON Schema](BDPv4-QBrain-Implementation-Plan.schema.json) passed on the saved document. Verified 13 unique TODO-backed inline slice references, 24 gates, 20 acyclic TODO prerequisites and 126 typed artifact edges. Checked workspace and scope, exact reference resolution, prior reachable producer order, unique output owners, 8 baseline pins and 15 planned output version registrations. The [prior validation receipt](../receipts/migration/PLAN-WEBREQS-001/migration-verification.json) pins the revision before the storyboard wording correction and records the 20 missing fields under the stricter approval-candidate schema.

**Approval readiness.** Provisioning approval covers the records and draft bindings. The operator approved the UI on 2026-11-28. Current-revision storyboard and C4 receipts are linked above. All 20 ownership assignments were approved and entered. The [worktree preflight](../receipts/migration/PLAN-WEBREQS-001/worktree-preflight.json) records the verified migration inputs and preserves the pre-approval ownership diagnostic at `602a68e`. The current YAML passes strict validation, with the exact-revision plan approval record still unset. For the next HV packet, use a one-based crosswalk: new packet task number = legacy task number + 1, so legacy Tasks 0 through 12 become packet Tasks 1 through 13. Preserve the phase IDs, TODO IDs, and historical task numbers and receipts. D03 blocks live audit, and planned outputs need exact receipts before consumption. No completion projection, new HV gate result, plan approval, implementation, or release was entered. D12 excludes Director. D11 retains only the six exact permanent skips in the full repository unit gate, with zero targeted or cumulative group skips. The recorded acceptance flags and historical HV remain evidence for their own scope.

MCP audit session `Codex-20261126T205432Z-plugin-session`, request `req-20261127T155846Z-webreqs-approved-provision`.