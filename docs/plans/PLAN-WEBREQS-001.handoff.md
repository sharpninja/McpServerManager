# PLAN-WEBREQS-001 migration handoff

## Resume point

The BDPv4 QBrain v0.8 migration and its ownership decisions are recorded on `main`. Resume from the [migration YAML](PLAN-WEBREQS-001.migration-draft.yaml), the [migration ledger](PLAN-WEBREQS-001.migration-ledger.md), and the [companion schema](BDPv4-QBrain-Implementation-Plan.schema.json). The [legacy plan](../architecture/mcp-web/IMPLEMENTATION-PLAN-BDPV4.md) is retained for source anchors and historical evidence.

- Source base `15537b2a2f61213f23020aa9ad84ddc97fdfaa52`.
- Migration and evidence commit `602a68e`. Ownership-approved plan revision `20be9bf72ed7011714eee4157cf72ab04e69530d`.
- SHA-256 of the ownership-approved YAML `3A9BB61BCDE905B34C755D15E04442A78280A45377F01F378E11FE7C251E5AC5`.
- The saved revision passed the v0.8 draft and strict `approvalCandidate` schema checks. The ledger records nested duplicate-key rejection and separate checks for QBrain identity, an acyclic dependency graph, reference resolution, and artifact producers. The earlier [preflight receipt](../receipts/migration/PLAN-WEBREQS-001/worktree-preflight.json) retains the pre-ownership diagnostics.
- The exact-revision plan approval record is unset. Provisioning, UI, and ownership approvals are captured in the ledger. Hostile validation for the migrated plan remains unlaunched.

## QBrain delivery and scope

- Use the registered McpServerManager workspace and umbrella `PLAN-WEBREQS-001`. All 13 charter rows were provisioned and read back as ordinary TODOs. The ledger records 0 reused, 13 created and verified, and 0 unresolved slice bindings. There are 20 TODO prerequisites, 24 gates, and 126 typed artifact edges covering 8 baseline pins and 15 planned output versions. The umbrella expresses ownership and is absent from the prerequisite lists.
- For a future review packet, use Tasks 1–13 in charter order. Packet number is the legacy task number plus one. Keep phase IDs, QBrain IDs and historical task numbers stable.
- Codex owns implementation and delivery for all 13 slices. Payton Byrd owns the six previously unassigned baselines. Planned output versions retain their verified QBrain producers.
- The 13 binding rows retain their [source and readback receipts](PLAN-WEBREQS-001.migration-ledger.md#provisioned-bindings-and-validation). They were open on readback. The docs refresh changed zero QBrain requirements, acceptance criteria, use cases, or TODO completion states.
- D12 excludes Director implementation, migration, parity, and review. D11 permanently permits the six named Copilot skips with reason `Copilot tests are disabled.` in full repository unit gates. Targeted and cumulative groups require zero skips. The exact names and scope are in the ledger.

### Fixed review roster

1. `SLICE-WEBREQS-000` Governance and gate baseline.
2. `SLICE-WEBREQS-001` Host-neutral contracts and CQRS.
3. `SLICE-WEBREQS-002` Requirements shell and workspace scope.
4. `SLICE-WEBREQS-003` Catalog and authoring.
5. `SLICE-WEBREQS-004` Traceability and coverage.
6. `SLICE-WEBREQS-005` Layers and effective requirements.
7. `SLICE-WEBREQS-006` Exceptional recovery.
8. `SLICE-WEBREQS-007` Requirements documents.
9. `SLICE-WEBREQS-008` Use-case aggregates and coverage.
10. `SLICE-WEBREQS-009` Graph authoring and diagrams.
11. `SLICE-WEBREQS-010` Audit availability and conditional live audit.
12. `SLICE-WEBREQS-011` Web and Hybrid integration and smoke.
13. `SLICE-WEBREQS-012` Closure and packaging handoff.

## Evidence for the plan-ready gate

- Read the [Structurizr validation](../receipts/migration/PLAN-WEBREQS-001/structurizr-validation.txt) and [rendered-view review](../receipts/migration/PLAN-WEBREQS-001/structurizr-view-review.md) for the pinned DSL revision. The [AssetReview storyboard receipt](../receipts/migration/PLAN-WEBREQS-001/assetreview-storyboard-validation.json) records frame and branch traces for linked use cases 10230–10236. The operator's UI approval and the absence of a separate use-case approval gate are recorded in the ledger.
- D03 leaves the live audit dependency open. Phase 10 can deliver the explicit authoritative-unavailable path under its execution gate. Use case 10236 steps 554 and 555 await the live audit contract. The plan-ready storyboard walk covers the explicit unavailable and operational-state paths.
- The migration records 4 of 62 accepted criteria in its earlier workspace readback and preserves historical HV receipts within their reviewed scope. The historical 97/97 result does not establish a later gate verdict. For services or CQRS handlers, UI validation applies only where the criterion assigns behavior to the UI.
- When plan-ready HV is requested, prepare it with the installed `hv-request` workflow. Pin the request and decisions, source base, `20be9bf` plan revision, schema, authoritative TODO readbacks and the evidence due at `plan-ready`. Use GPT-6.2-SOL High with cross-machine routing for a future authorized Codex HV. Preserve the request and response JSONL and full verdict in the session log. Production-bound tests, runtime screenshots, packaging, and full gate TRX receipts belong to the applicable execution gates.

## Documentation publication

- The project README, Web UI requirements and Web architecture pages now describe the migrated design and link to the pinned plan and receipts. The architecture navigation adds the MVVM data resolution pattern and both DI convergence views.
- The [wiki manifest](../wiki.yaml) resolves all 17 page targets. The [MCP wiki export](../requirements/requirements-wiki-documents.zip) contains 39 entries and all 17 manifest pages per platform. SHA-256 `D004FFFE105857A4A5083DAA0CCCFBA43A1D02D63A7466BD513C7312212A115F`.
- The wrap-up inventory read 66 functional requirements, 79 technical requirements, 25 test requirements, and 97 mappings. No requirements changes were needed for the documentation work.
- Continue from the isolated `main` worktree. Verify the current workspace marker and history before MCP writes. Keep the original shared checkout's unrelated work separate, apply the operator's latest explicit scope, and reload the complete operator profile after any context compaction.
