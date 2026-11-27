# Web Requirements Management — Byrd Development Process v4 Plan

- Status: Phase 1 complete. Phases 2 through 12 remain gated.
- Execution TODO: `PLAN-WEBREQS-001`
- Implementation authorization: Phase 0 and Phase 1 granted by the operator. Phase 1 authorization is recorded in MCP turn `req-20261126T194634Z-phase1-goal`.
- Current scope: Director is outside this plan under D12.
- Architecture baseline: `docs/architecture/mcp-web/README.md` and `docs/architecture/mcp-web/structurizr/workspace.dsl`
- Approved UI baseline: `docs/wireframes/web-ui/requirements/_manifest.md`
- Canonical functional requirements: `FR-WEB-004` through `FR-WEB-015`
- Canonical use cases: `10230` through `10236`

## 1. V² outcome

### Viable

McpServer Web provides a complete workspace-scoped Requirements Management subsystem that uses QBrain as the source of truth, QuadBrain chat completions for blank-ID candidate creation, UI.Core CQRS and reusable ViewModels for shared behavior, Web adapters for transport and authentication, and the same Razor component surface in Web and Windows Hybrid.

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
- Director implementation, migration, parity, and review under D12. The repository architecture gate retains its existing separation check.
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
- TestDesign → TestReady: the named tests exist and their success-path substitutes prove the test model and orchestration assumptions while explicit negative controls fail for the expected missing or forbidden behavior.
- TestReady → Implementing: the success-mock gate and expected negative controls are green and documented before production implementation begins.
- Implementing → Validating: the real implementation passes the slice tests after refactoring without weakening assertions.
- Validating → Complete: current and prior targeted unit groups pass with zero failures and zero skips. The full-unit gate requires zero failures and exactly the six permanent Copilot skips in D11. Coverage, configuration, traceability, architecture, integration, documentation, and hostile validation gates pass.

The implementer never self-certifies a phase. A separate hostile validator reviews final-head source and supplied immutable gate receipts without building or running tests, then issues matching Markdown and JSON receipts with `OverallVerdict: AGREE` before the phase task is marked done.

## 5. TDD and coverage policy

CQRS handler evidence can establish acceptance of a criterion when it proves every behavior the criterion specifies. Require UI validation only for behavior the criterion explicitly assigns to the UI. For a criterion with several behaviors, record evidence for each before marking the criterion satisfied.

Each phase follows this order:

1. Derive acceptance tests from the scoped FR, AC, TR, TEST, UC, approved UI, and current QBrain contract.
2. Add the named tests with success-path substitutes and prove the test model reaches the intended boundary. This is the Byrd success-mock validation gate.
3. Add and record explicit negative controls for each missing or forbidden behavior; verify they fail for the expected reason without changing production behavior.
4. Begin production implementation only after the success-mock gate is green and every expected negative control is established, then implement the smallest real behavior that reaches GREEN.
5. Refactor while the focused tests remain green.
6. Run the phase unit group.
7. Run every prior Requirements unit group.
8. Run the full unit suite with zero failures and exactly the six permanent Copilot skips authorized in D11.
9. Only then run integration, bUnit, aiUnit, smoke, or package validation in the phase scope.
10. Run configuration, traceability, architecture, and hostile-validation gates.

Coverage requirements:

- Every scoped FR acceptance criterion has at least one executable test or a dependency-blocked test that prevents TestReady.
- Touched handlers, adapters, and ViewModels achieve at least 90% line coverage in every feature phase.
- Contract and mapper cases cover 100% of supported requirement kinds, result variants, and typed failure variants in the phase.
- Accessibility and approved-wireframe coverage is scenario-based: every affected route, dialog, system state, and approved asset is exercised.
- Every declared gate requires zero failures. The full-unit gate requires the six D11 skips and rejects every other skip. All targeted and cumulative test groups require zero skips. Deferred work remains in the TODO.

## 6. Secondary NUKE quality-gate project contract

Phase 0 creates a separate NUKE project at `build-requirements/Requirements.Build.csproj`, with its build class and helpers contained beneath `build-requirements/`. It also creates independent repository-root launchers named `requirements-build.ps1` and `requirements-build.sh`.

The secondary project owns the `TestGroups`, `RequirementsCoverage`, `Test`, `ValidateConfig`, `ValidateTraceability`, and `ValidateArchitecture` targets and the `TestGroup` and `MinimumLineCoverage` parameters. It may invoke the solution, test projects, coverage collector, Structurizr CLI, and read-only requirement projections as inputs. It must not reference, import, compile, patch, or extend `build/Build.csproj`, `build/Build.cs`, its partial classes, root `build.ps1`, or root `build.sh`.

After Phase 0, every feature phase uses these exact commands from the repository root:

```powershell
pwsh -File ./requirements-build.ps1 TestGroups --TestGroup Requirements.P<n>.<Name> --Configuration Release
pwsh -File ./requirements-build.ps1 RequirementsCoverage --TestGroup Requirements.P<n>.<Name> --MinimumLineCoverage 90 --Configuration Release
pwsh -File ./requirements-build.ps1 Test --TestRunId <run-id> --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateConfig --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateTraceability --TestGroup Requirements.P<n>.<Name> --TestRunId <run-id> --Configuration Release
pwsh -File ./requirements-build.ps1 ValidateArchitecture --Configuration Release
```

Linux uses the same targets through `./requirements-build.sh`.

`TestGroups` runs the selected group plus all prior Requirements groups. `Test` runs the repository's complete unit scope. `RequirementsCoverage` fails when a touched handler, adapter, or ViewModel falls below the threshold. `ValidateTraceability` fails for unmapped FR/TR/TEST/AC/UC evidence. `ValidateArchitecture` enforces CQRS, host-neutral UI.Core, presentation-only Razor, no Director-to-Web dependency, and no duplicated host workflow.

The repository's existing NUKE project remains the unchanged packaging and deployment authority. Phase 12 may call its already-existing targets for package validation, but this feature plan adds no target, parameter, dependency, source file, or behavior to that project.

## 7. Decision register

Phase 0 cannot exit until each item is recorded as an operator-approved PlanningDecision or an external dependency with an explicit blocked behavior.

- D01 — APPROVED: Structurizr CLI `2026.10.26` through the pinned `structurizr/structurizr` container image and the secondary NUKE `ValidateArchitecture` target.
- D02 — Historical Director compatibility decision. D12 supersedes its implementation and migration scope.
- D03 — DEPENDENCY BLOCKED: no authoritative QBrain audit query contract is available; implement only explicit authoritative-unavailable behavior until paging, retention, authorization, correlation, and redaction are supplied.
- D04 — APPROVED: response-native document delivery, using buffered content when QBrain returns content and server-side export metadata when QBrain returns metadata.
- D05 — APPROVED: use opaque server-authored concurrency tokens for requirement, layer, use-case, graph, and diagram updates.
- D06 — APPROVED: invent no browser batch limit; QBrain remains authoritative and returned per-record details are retained.
- D07 — APPROVED: diagram stale tokens are server-authored; browser timestamps never establish authoritative freshness.
- D08 — APPROVED: use the normal kind-specific QBrain get operation for collision checks unless QBrain exposes a dedicated existence query.
- D09 — APPROVED: route hostile validation cross-machine from PAYTON-LEGION2 to LAB-OMARCHY with the live Global-memory-selected model and effort; reviewers consume supplied evidence and do not build or run tests.

- D10 — APPROVED for Phase 0 only (operator, 2026-11-26, MCP request `req-20261126T124719Z-copilot-phase0-exception`): the full-unit gate permits the six named Copilot tests to be reported as skipped with reason `Copilot tests are disabled.`. Require all six approved test identities exactly once as passed or skipped with the approved reason, plus zero failures and zero other skips. This historical Phase 0 decision is superseded by the standing D11 rule.
- D11 — APPROVED as a standing exception (operator, 2026-11-26, MCP turn `req-20261126T194945Z-copilot-permanent`): keep the six named Copilot tests permanently skipped and otherwise untouched. In every phase, the full-unit gate requires each of the six identities exactly once with reason `Copilot tests are disabled.`. Missing, duplicate, re-enabled, or additional skipped tests and any failure fail the gate. The `PermanentlySkippedCopilotTests` map in `build-requirements/RequirementsGatePlanner.cs` lists the exact identities. Targeted and cumulative `TestGroups` still require zero skips.
- D12 — APPROVED by operator scope direction (MCP turn `req-20261127T022511Z-director-out-of-scope`): Director is outside this plan. This supersedes Director implementation, migration, parity, and review work in the prior plan. The existing separation boundary and the standard repository-wide unit inventory remain repository constraints.

## 8. Phase charters

### Phase 0 — Governance, quality-gate bootstrap, and baseline

- State: Complete. Phase 1 Round 2 cleared the shared D11 regression R07 at AGREE, with 100% accuracy and 100% completeness (7 PASS, 0 FAIL, 0 UNKNOWN).
- Regression review receipts: `docs/receipts/hv/phase1-r2-20261126T201958/request.jsonl`, `docs/receipts/hv/phase1-r2-20261126T201958/response.jsonl`, and `docs/receipts/hv/phase1-r2-20261126T201958/verdict.json`. Reviewer MCP session `Codex-20261127T022835Z-webreqs-phase1-r2-hv`, turn `req-20261127T022835Z-webreqs-phase1-r2-hv`. The local failsafe verified the complete verdict bytes. Server readback timed out.
- TODO task: Phase 0
- Trace: `TR-WEB-ARCH-004`, `TR-WEB-QUALITY-016`, `TEST-WEB-015`
- Latest hostile validation: Round 14 `AGREE` overall and for Task 0, with 100% accuracy and 100% completeness. The reviewer recorded 15 claims PASS, 0 FAIL, 0 UNKNOWN and 9 criteria PASS, 0 FAIL, 0 UNKNOWN, with 1 out of scope. The full unit gate passed with 945 passed, 6 D10-approved skips, and 0 failed across 951 tests. Task 0 was marked complete after this review. Phase 1 Round 1 reopened the shared D11 metadata regression. Receipts: `docs/receipts/hv/phase0-r14-20261126T082009/request.jsonl`, `docs/receipts/hv/phase0-r14-20261126T082009/response.jsonl`, `docs/receipts/hv/phase0-r14-20261126T082009/verdict.json`, and `docs/receipts/hv/phase0-r14-20261126T082009/mcp-persistence-receipt.json`. MCP session `Codex-20261126T142627Z-plugin-session`, turn `req-20261126T142705Z-prompt-4ee6`. The reviewed plan is preserved as `docs/receipts/hv/phase0-r14-20261126T082009/plan-before-completion.md`.

Round 12 remediation and review scope (2026-11-19):

- Changes under review are limited to Round 11 findings F1 through F4 and their direct blast radius.
- F1: preserve the complete receiver path for a transport invoked through conditional access before a tracked member, with `ArchitectureValidator_RejectsFactoryCreatedTransportCalledViaConditionalMemberChain`.
- F2: reject fully qualified and static-import direct I/O in Requirements ViewModels, with `ArchitectureValidator_RejectsFullyQualifiedFileIoInRequirementsViewModel` and `ArchitectureValidator_RejectsStaticImportedFileIoInRequirementsViewModel`.
- F3: evaluate legal false `Exists(...)` MSBuild conditions when selecting `Choose` branches, with `ArchitectureValidator_RejectsDirectorWebCompileViaChooseOtherwiseWhenWhenUsesFalseExistsCondition`.
- F1-F3 remediation implemented: the four hostile-review controls and three direct blast-radius controls (`ArchitectureValidator_AllowsUntrackedConditionalMemberWithSameTerminalName`, `ArchitectureValidator_AllowsUnusedStaticFileImportInRequirementsViewModel`, and `ArchitectureValidator_AllowsSafeCompileWhenExistsConditionIsTrue`) pass 7/7 with zero skips on 2026-11-19.
- F4: regenerate immutable unit, gate, and pre-HV evidence after the scoped Phase 0 project-source inventory is stable.
- F4 scope boundary: auxiliary `sites/` and `.openai/` dashboard artifacts are not Phase 0 project source and are excluded from hostile-validation identity. A `.gitignore` change is material only when it removes or hides in-scope project source; rules affecting only those auxiliary artifacts do not invalidate evidence.
- The first Round 12 launch was cancelled after its request incorrectly broadened F4 to auxiliary Site metadata. Its partial artifacts are diagnostic only and are not a verdict or completion authority.
- Scoped Round 12 result: F1, F3, and F4 PASS. F2 FAIL remains only for two direct-blast-radius cases: a cross-file `global using static` direct-I/O call is not propagated into the ViewModel analysis, and a callable field/property that shadows a statically imported method is falsely classified.
- Required F2 controls from the scoped verdict are `ArchitectureValidator_RejectsGlobalStaticImportedFileIoInRequirementsViewModel` and `ArchitectureValidator_AllowsMemberShadowedStaticImportCallInRequirementsViewModel`. Round 13 subsequently verified both controls, including separate delegate-field and delegate-property cases.
- Requirements in flux are limited to `TR-WEB-ARCH-004` acceptance criteria 02 and 03, `TR-WEB-QUALITY-016` acceptance criteria 02 through 04, and `TEST-WEB-015` acceptance criterion 02.
- Round 11 PASS claims A1 through A5, A7 through A10, and A12 through A15 are retained as prior evidence, not represented as completed plan tasks. Task 0 is the indivisible plan task and receives a full Round 12 verdict because it is open and shares requirements in flux (`MEMORY-HV-100` rule 3.2).
- Tasks 1 through 12 have no implementation requirement in flux from these changes and remain out of scope (`MEMORY-HV-100` rule 3.4).
- Task 0 is marked complete in this plan and the live TODO only if its own verdict for the current evidence is `AGREE` with accuracy and completeness both at least 98, citing the paired request/response JSONL and durable session-log verdict (`MEMORY-HV-100` rules 1.2 and 2.1).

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.Web.Tests/Architecture/RequirementsBuildGateTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsTraceabilityGateTests.cs`

Negative control established after the green success-mock gate: the secondary NUKE project, independent launchers, required targets, parameters, trace rules, architecture checks, and isolation assertions are absent.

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

- State: Complete. Round 7 returned independent AGREE at 100% accuracy and 100% completeness overall (62 PASS, 0 FAIL, 0 UNKNOWN) and for Task 1 (61 PASS, 0 FAIL, 0 UNKNOWN). No Phase 0 regression.
- Round 7 receipts: `docs/receipts/hv/phase1-r7-20261127T005522/request.jsonl`, `docs/receipts/hv/phase1-r7-20261127T005522/response.jsonl`, `docs/receipts/hv/phase1-r7-20261127T005522/verdict.json`, and `docs/receipts/hv/phase1-r7-20261127T005522/mcp-persistence-receipt.json`. MCP review session `Codex-20261127T070259Z-webreqs-r7-review`, request `req-20261127T070259Z-webreqs-r7-review`. Full Phase 1 gate: `docs/receipts/hv/phase1-r7-20261127T005522/validated-gates-final.json`.
- TODO task: Phase 1
- Green mock gate: `TestResults/phase1-foundation-mock-20261126T135825/test-groups.log` (126 passed), followed by the capability-variant mock gate at `TestResults/phase1-capability-variants-mock-20261126T140216/test-groups.log` (135 passed).
- Round 1 found that the original receipts did not establish the required order for later capability and state tests. The repeated increments retain the mock fixtures, negative controls, and pre-change source hashes in `TestResults/phase1-r2-remediation-mock-20261126T201229/mock-proof.json` (208 passed) and `TestResults/phase1-r2-trace-mock-20261126T201624/mock-proof.json` (209 passed). After each mock run, its frozen assertions bind to the corrected production path. The original receipts are retained as historical evidence.
- Round 3 isolates the two host scopes and aligns candidate validation with normal creation. The mock and production runs each passed 217 tests before the D12 scoped roster update. With D12 applied, the cancelled retry, command prerequisites, failure routing, and trace ownership increment passed 226 tests in each lane. The Round 3 receipt lists each pair and its frozen inputs.
- Round 4 retains the historical chronology finding and adds a new ordered increment. A cancelled catalog request discards late success and keeps only the prior result for the exact scope and filter. Recovery and direct ingest use one prerequisite boundary. The executable trace distinguishes Markdown and wiki confirmation (AC-WEB-011-01) from the authority's created, updated, deleted, skipped, and error results (AC-WEB-011-02). The independent mock, same-case production binding, and refactor each passed 233 tests. Receipts are `TestResults/phase1-r4-current-behavior-mock-20261126T220556/mock-proof.json`, `TestResults/phase1-r4-current-behavior-binding-20261126T221603/binding-proof.json`, and `TestResults/phase1-r4-current-behavior-refactor-20261126T221732/refactor-proof.json`.
- Round 5 proves native canonical and wiki ingest success separately and preserves typed QBrain errors through the confirmed ingest port without refreshing on failure. The trace validator requires both result evidence owners for AC-WEB-011-02. The independent mock and same-case production binding each passed 236 tests. Receipts are `TestResults/phase1-r5-ingest-evidence-mock-20261126T230554/mock-proof.json` and `TestResults/phase1-r5-ingest-evidence-binding-20261126T230727/binding-proof.json`.
- Round 6 preserves the optional actor name supplied by QBrain for an ordered use-case step under AC-WEB-012-02, including a referenced actor outside the attached actor list and a null name. The existing named use-case detail round trip rejects omitted names and invented names. The independent mock and same-case production binding each passed 236 tests. Receipts are `TestResults/phase1-r6-usecase-fidelity-mock-20261127T000041/mock-proof.json` and `TestResults/phase1-r6-usecase-fidelity-binding-20261127T000153/binding-proof.json`.
- Round 7 preserves a successful ignored-only ingest result without requesting refresh. Ingest requests refresh only when QBrain reports a positive created, updated, or deleted count in any category. The exact AC-WEB-011-02 owners cover changed success, ignored-only success, and typed authority errors. The independent mock and same-case production binding each passed 238 tests. Receipts are `TestResults/phase1-r7-ingest-refresh-mock-20261127T005500/mock-proof.json` and `TestResults/phase1-r7-ingest-refresh-binding-20261127T005640/binding-proof.json`.
- Trace: `FR-WEB-004`, `FR-WEB-005`, `FR-WEB-006`, `FR-WEB-007`, `FR-WEB-008`, `FR-WEB-009`, `FR-WEB-010`, `FR-WEB-011`, `FR-WEB-012`, `FR-WEB-013`, `FR-WEB-014`, `FR-WEB-015`; `TR-WEB-ARCH-004`, `TR-WEB-QUALITY-016`; `TEST-WEB-004`, `TEST-WEB-005`, `TEST-WEB-006`, `TEST-WEB-007`, `TEST-WEB-008`, `TEST-WEB-009`, `TEST-WEB-010`, `TEST-WEB-011`, `TEST-WEB-012`, `TEST-WEB-013`, `TEST-WEB-014`, `TEST-WEB-015`
- Use cases: 10230, 10231, 10232, 10233, 10234, 10235, 10236

V²: Establish one testable shared model and orchestration boundary before any page implements behavior.

Deliverables:

- UI.Core domain records for requirement kinds, keys, summaries, native detail, criteria, mappings, layers/effective results, recovery, documents, use cases, graphs/diagrams, audit, paging, typed failures, concurrency, and operation results.
- Interface-segregated cancellation-aware ports for catalog, traceability, layers, recovery, documents, use cases, audit, and identifier generation.
- CQRS commands and queries grouped by capability; messages contain primitives and host-neutral domain DTOs only.
- Handlers for authorization, sequencing, typed failure translation, and deterministic refresh outcomes.
- Reusable state and ViewModel foundations with no network, filesystem, process, or service-construction work.
- One compatibility boundary for existing `RequirementsMessages.cs`, `IRequirementsApiClient`, and existing requirement ViewModels.
- Scoped DI registration contract shared by Web and Hybrid.

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementContractRoundTripTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsMessageShapeTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsHandlerSuccessTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsViewModelDispatchTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Architecture/RequirementsBoundaryTests.cs`
- `tests/McpServerManager.Web.Tests/RequirementsFoundationHostTests.cs`
- `tests/McpServerManager.Web.Tests/Architecture/RequirementsGateBehaviorTests.cs` (cumulative executable trace)

Negative control established after the green success-mock gate: missing records, ports, messages, handlers, ViewModels, registration, and lossless compatibility mapping.

Success-mock validation: successful substitutes return every native result variant; handlers make the expected call once, make no unrelated calls, preserve workspace-independent data, and return deterministic refresh scopes.

Phase 1 acceptance mapping:

- `RequirementContractRoundTripTests` checks native details, ordered criteria, scope keys, schema-v1 graphs, and the native use-case aggregate including special requirements and extension points. `RequirementsHandlerSuccessTests` forwards populated authority fixtures for overview and traceability, the effective layer partitions, the stored recovery run, native document variants, and the audit port.
- Host-neutral message shapes and segregated ports are covered by `RequirementsMessageShapeTests` and `RequirementsBoundaryTests` (TR-WEB-ARCH-004 and the Phase 1 contract portions of TEST-WEB-004 through TEST-WEB-015). Commands and queries carry workspace context, primitives, and domain models. Transport, rendering, and authentication types remain at the host boundary.
- Capability routing, authorization, cancellation, failure translation, identifier sequencing, and deterministic refresh are covered by `RequirementsHandlerSuccessTests` (FR-WEB-004 through FR-WEB-015 as foundation contracts, including AC-WEB-006-03 and AC-WEB-015-02). A result may request refresh only for a completed mutation. Recovery replay and conflict remain distinct, and the audit dependency has an explicit unavailable outcome.
- `RequirementsViewModelDispatchTests` exercises workspace switching, late replies, safe filter retention, and draft clearing. Generation changes use the same ordinal comparison as the host scope and authorization, including when only path casing changes. The original scope can also be selected again while an older request is pending. A cancelled retry retains only the previously loaded catalog for the exact scope and filter and preserves the current workspace draft.
- `RequirementsFoundationHostTests` exercises the actual Web and Hybrid dispatcher and connection monitor. A disconnected catalog retains the last snapshot and avoids the catalog port. A retry after recovery replaces the snapshot, and the unbound audit capability reports its own unavailable state.
- Normal candidate generation uses the kind-specific grammar enforced by QBrain `RequirementsWorkflow` on the normal FR, TR, and TEST create paths. The generated response must be the complete identifier, including valid alphanumeric segments and the three-decimal-digit suffix. Cancellation after generation stops before the collision query.
- The same scoped registrations must resolve from the Web and Hybrid composition root. `RequirementsFoundationHostTests` verifies that concurrent scopes keep independent workspace selection, transport state, and authorization, including when one scope changes its selection while the other has an outstanding read. `RequirementsBoundaryTests` verifies the fail-closed behavior of unbound capability ports under AC-TR-WEB-ARCH-004-03.
- Phase 1 acceptance requires the contract, handler, state, and host evidence named in the phase manifest. Read the cumulative run and Cobertura reports for AC-TEST-WEB-015-02 and the ordered mock, binding, and exit receipts for AC-TR-WEB-QUALITY-016-02. Apply the criterion acceptance rule in section 5 to behavior fully proven in this phase. Record any remaining evidence under the phase responsible for that behavior. The Phase 0 gates are re-run cumulatively, with full-unit results evaluated under D11.

GREEN and refactor: add the smallest contracts and orchestration needed by later phases; centralize mapping and typed failures; keep page/rendering types out of UI.Core.

Coverage: 100% supported kind/result/failure contract cases; at least 90% line coverage on touched handlers and ViewModels.

Gate: `Requirements.P1.Foundation` plus all Phase 0 gates.

Exit:

- UI.Core is host-neutral and interface-segregated.
- Web and Hybrid can resolve the same scoped graph.
- Architecture and traceability gates pass.
- Hostile validator agrees.

Rollback: additive contracts can remain unused behind the existing compatibility boundary.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsShellViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsShellComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsOverviewComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsOperationalStateTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsWorkspaceSwitchTests.cs`

Negative control established after the green success-mock gate: routes, shell state, overview projection, invalidation, and accessible state presenters are absent.

Success-mock validation: successful overview and permission substitutes produce the approved state; workspace switch proves the old snapshot is never presented as current.

GREEN and refactor: implement shared components and ViewModel projections; move no business rules into Razor.

Coverage: every AC on FR-WEB-004 and the Phase 2 subset of FR-WEB-015; at least 90% line coverage on touched handlers and ViewModels; 100% shell state variants.

Gate: `Requirements.P2.Shell`, then P0–P2, full unit, bUnit, traceability, architecture, and hostile validation.

Rollback: remove route/nav registration and shared shell components; no server state changes.

### Phase 3 — Catalog, editor, Markdown, acceptance criteria, CRUD, batch, delete, and blank ID

- State: Draft
- TODO task: Phase 3
- Trace: `FR-WEB-005`, `FR-WEB-006`, `FR-WEB-007`, `FR-WEB-015`; `TR-WEB-CATALOG-005`, `TR-WEB-ID-006`, `TR-WEB-CRITERIA-007`; `TEST-WEB-005`, `TEST-WEB-006`, `TEST-WEB-007`, `TEST-WEB-015`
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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementCatalogHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementEditorViewModelTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/AcceptanceCriteriaHandlerTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/QuadBrainIdentifierGeneratorTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementCatalogComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementEditorComponentTests.cs`

Negative control established after the green success-mock gate: native detail round-trip, Markdown tabs, criteria operations, mutation sequencing, and identifier workflow are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityQueryHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementsTraceabilityViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementTraceabilityApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsTraceabilityComponentTests.cs`

Negative control established after the green success-mock gate: joined projection, filters, repairs, and refresh scopes are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementLayerViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementLayerComponentTests.cs`

Negative control established after the green success-mock gate: split service ownership, immutability, effective projection, and concurrency handling are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHashTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementRecoveryViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementRecoveryComponentTests.cs`

Negative control established after the green success-mock gate: payload identity, sequencing, replay/conflict, and bounded field model are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementDocumentViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementDocumentWorkspaceIsolationTests.cs`

Negative control established after the green success-mock gate: confirmation, result projection, selectors, transfer behavior, and isolation are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseAggregateContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseCatalogComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseEditorComponentTests.cs`

Negative control established after the green success-mock gate: aggregate mapping, ordering, lifecycle, product, Realizes, and coverage behavior are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseGraphContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/UseCaseDiagramViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramApiClientAdapterTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/UseCaseDiagramComponentTests.cs`

Negative control established after the green success-mock gate: graph round trip, editor operations, source separation, stale protection, and last-valid rendering are absent.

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

Named acceptance and negative-control tests:

- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditContractTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditHandlerTests.cs`
- `tests/McpServerManager.UI.Core.Tests/Requirements/RequirementAuditViewModelTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementAuditUnavailableComponentTests.cs`
- Deferred-but-not-skipped integration tests are created only when D03 exists; until then they remain a blocked TODO and are not part of a declared executable gate.

Negative control established after the green success-mock gate: audit contracts and explicit authoritative-unavailable behavior are absent.

Success-mock validation: unavailable result produces the approved state and no local event synthesis. After D03, successful authoritative pages preserve server redaction and correlations.

GREEN and refactor: implement unavailable behavior first. Implement the live adapter only after the server contract is approved.

Coverage: 100% unavailable, permission, redaction, paging, filter, and detail variants that exist in the approved contract; every currently implementable AC; at least 90% line coverage on touched code.

Gate: `Requirements.P10.Audit`, then P0–P10 and standard gates.

Exit distinction:

- FR-WEB-014 may be satisfied for the current server state by AC-WEB-014-04 and the authoritative-unavailable UI.
- The live-audit sub-slice remains Blocked, not skipped or falsely complete, until D03 is supplied.

Rollback: remove live adapter registration and return to explicit authoritative-unavailable.

### Phase 11 — Web and Hybrid integration, visual and accessibility validation, and smoke

- State: Draft
- TODO task: Phase 11
- Trace: `FR-WEB-004`, `FR-WEB-005`, `FR-WEB-006`, `FR-WEB-007`, `FR-WEB-008`, `FR-WEB-009`, `FR-WEB-010`, `FR-WEB-011`, `FR-WEB-012`, `FR-WEB-013`, `FR-WEB-014`, `FR-WEB-015`; `TR-WEB-ARCH-004`, `TR-WEB-AUDIT-014`, `TR-WEB-CATALOG-005`, `TR-WEB-CRITERIA-007`, `TR-WEB-DIAGRAM-013`, `TR-WEB-DOCS-011`, `TR-WEB-ID-006`, `TR-WEB-LAYER-009`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016`, `TR-WEB-RECOVERY-010`, `TR-WEB-SHELL-004`, `TR-WEB-TRACE-008`, `TR-WEB-USECASE-012`; `TEST-WEB-004`, `TEST-WEB-005`, `TEST-WEB-006`, `TEST-WEB-007`, `TEST-WEB-008`, `TEST-WEB-009`, `TEST-WEB-010`, `TEST-WEB-011`, `TEST-WEB-012`, `TEST-WEB-013`, `TEST-WEB-014`, `TEST-WEB-015`; UCs 10230, 10231, 10232, 10233, 10234, 10235, 10236

V²: Prove the subsystem behaves consistently across shared Web and Hybrid surfaces.

Deliverables:

- QBrain and QuadBrain contract tests using the actual configured client package.
- Web/Hybrid registration and scoped-lifetime validation.
- End-to-end bUnit journeys for every use case and operational state.
- aiUnit screenshot and accessibility comparison against every approved wireframe and storyboard asset.
- Windows Hybrid smoke and Linux `mcp-web` smoke on packaged binaries.
- No CI/CD dependency.

Named acceptance and negative-control tests:

- `tests/McpServerManager.Web.Tests/Requirements/RequirementsCrossHostRegistrationTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsEndToEndComponentTests.cs`
- `tests/McpServerManager.Web.Tests/Requirements/RequirementsAccessibilityTests.cs`
- aiUnit scenario definitions and evidence under `tests/aiunit/requirements/`, keyed to every asset in `docs/wireframes/web-ui/requirements/_manifest.md`.

Negative control established after the green success-mock gate: cross-host parity, complete journeys, approved-asset comparisons, and packaged runtime smoke are absent.

Success-mock validation: full success journeys use controlled QBrain/QuadBrain fixtures before live smoke; auth and workspace changes are explicit in every fixture.

GREEN and refactor: close host-specific wiring only; do not fork shared behavior to make one host pass.

Coverage: preserve every prior line-coverage threshold; 100% of approved assets, routes, dialogs, system states, use cases, supported host registrations, and package-launch variants.

Gate: `Requirements.P11.CrossHost`, P0–P11, full unit, integration, bUnit, aiUnit, Windows Hybrid smoke, Linux Web smoke, traceability, architecture, and hostile validation.

Rollback: restore compatibility registrations; package changes remain versioned and previous package stays installable.

### Phase 12 — Closure, documentation, packaging handoff, and retrospective

- State: Draft
- TODO task: Phase 12
- Trace: `FR-WEB-004`, `FR-WEB-005`, `FR-WEB-006`, `FR-WEB-007`, `FR-WEB-008`, `FR-WEB-009`, `FR-WEB-010`, `FR-WEB-011`, `FR-WEB-012`, `FR-WEB-013`, `FR-WEB-014`, `FR-WEB-015`; `TR-WEB-ARCH-004`, `TR-WEB-AUDIT-014`, `TR-WEB-CATALOG-005`, `TR-WEB-CRITERIA-007`, `TR-WEB-DIAGRAM-013`, `TR-WEB-DOCS-011`, `TR-WEB-ID-006`, `TR-WEB-LAYER-009`, `TR-WEB-OPS-015`, `TR-WEB-QUALITY-016`, `TR-WEB-RECOVERY-010`, `TR-WEB-SHELL-004`, `TR-WEB-TRACE-008`, `TR-WEB-USECASE-012`; `TEST-WEB-004`, `TEST-WEB-005`, `TEST-WEB-006`, `TEST-WEB-007`, `TEST-WEB-008`, `TEST-WEB-009`, `TEST-WEB-010`, `TEST-WEB-011`, `TEST-WEB-012`, `TEST-WEB-013`, `TEST-WEB-014`, `TEST-WEB-015`; UCs 10230, 10231, 10232, 10233, 10234, 10235, 10236; all mapped ACs and `PLAN-WEBREQS-001`

V²: Finish with reproducible evidence, truthful architecture, and a releasable local package rather than an implementation that is merely believed complete.

Deliverables:

- Full FR→TR→TEST→AC→UC→code→test evidence.
- XML documentation and dated change-log entries with canonical IDs, what changed, and why; no new CS1591 warnings.
- Structurizr proposed elements promoted to current only where verified.
- C4 diagrams, architecture README, operator configuration, audit-dependency status, migration notes, rollback notes, and package notes updated.
- Local package build for `mcp-web` by invoking the repository NUKE project's already-existing packaging targets unchanged; Windows and Linux payload inspection and generic-launcher validation.
- Matching hostile-validator Markdown and JSON receipts with AGREE.
- Retrospective and durable follow-up TODOs for legitimately deferred work.
- Release handoff. NuGet publish, production deployment, and Omarchy global installation require explicit release authorization.

Named acceptance and negative-control tests: no new product tests. Closure starts only after all prior groups are green. Documentation/traceability/package assertions must fail if evidence, IDs, payloads, launcher selection, or architecture status is missing.

GREEN and refactor: correct only evidence, docs, packaging metadata, or defects exposed by full validation; any behavioral defect returns to the owning feature phase and repeats its TDD cycle.

Coverage: no regression from prior thresholds, 100% traceability and approved-asset evidence, and the full-unit outcome required by D11.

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
- The repository architecture gate continues to enforce the separation boundary recorded in D12.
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
