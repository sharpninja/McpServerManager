# Requirements Management wireframe set

## Purpose

This set defines a complete Requirements Management subsystem for the McpServer Web project. The visual language follows the current Web shell: dark Primer-style header, workspace scope control, dense left navigation, Box panels, labels, compact tables, and green primary actions.

## Proposed routes

- `/requirements` — overview and quality summary
- `/requirements/catalog` — Functional, Technical, and Test requirement catalog
- `/requirements/{kind}/{id}` — requirement view/edit
- `/requirements/traceability` — FR → TR → TEST coverage matrix
- `/requirements/layers` — ordered layers and effective merged result
- `/requirements/layers/{key}` — layer metadata and current effective view
- `/requirements/recovery` — dry-run, atomic apply, replay, conflict, and run lookup
- `/requirements/documents` — direct ingest, generate, and download
- `/requirements/audit` — **proposed** general mutation history; requires a new QBrain endpoint

## QBrain source of truth

The set is reconciled against the live `workflow.requirements.listLayers` and
`workflow.requirements.effective` results for this workspace and against the
QBrain controllers/models in `F:/GitHub/McpServer`.

Existing QBrain shapes represented by the wireframes:

- FR: ID, title, body, workspace, priority, status, notes, structured acceptance
  criteria, scope start/end layer, linked use cases, created/updated timestamps.
- TR: the same lifecycle and scope fields as FR, without linked use cases.
- TEST: ID, title, condition, lifecycle/scope fields, notes, criteria, timestamps.
- Acceptance criterion: ID, text, satisfied flag, and evidence.
- Mapping: one FR with both `trIds` and `testIds`.
- Layer: immutable key/order, editable name/description/scope-end, workspace owner,
  timestamps, and a workspace-selected current layer.
- Effective result: current layer plus effective FR/TR/TEST/mappings and optional
  contributing product keys.
- Recovery: caller-supplied FR/TR/TEST upsert payload, dry-run create/update plan,
  idempotency key, payload hash, atomic apply, replay detection, and run lookup.
- Documents: Markdown/wiki ingest and functional/technical/testing/mapping/matrix/all
  generation. Wiki export supports a dump option.

IDs, counts, timestamps, and additional sample layers shown in the visual assets are
illustrative review data. The behavior, field shapes, operation boundaries, and current
`layer-1` baseline are grounded in QBrain.

## Interaction contracts

- Every page is scoped by the global workspace picker and repeats the active scope in the Requirements sidebar.
- Read-only users can browse, filter, inspect effective sets, generate documents, and inspect recovery runs.
- Authorized writers can create, edit, map, ingest, create/update layers, select the
  current layer, and apply recovery payloads.
- Hard deletes require explicit confirmation. Recovery supports a server dry-run; current
  document ingest applies directly and must say so before submission.
- Editors protect unsaved changes, expose validation inline, and preserve raw Markdown.
- Traceability gaps are actionable from the matrix without losing filter context.
- Layer key/order are immutable after creation. Requirements use start/end layer keys
  to define their applicability; selecting a current layer changes the effective view.
- Recovery is two-phase: dry-run the exact caller-supplied payload, then apply it with
  the same idempotency key and payload hash. A same-key/same-payload retry is a replay;
  a same-key/different-payload retry is a conflict.
- Loading, empty, stale, permission-denied, disconnected, and partial-failure states are designed explicitly.

## Existing capabilities represented

- Functional, Technical, and Testing requirement CRUD
- FR-to-TR and direct FR-to-TEST mappings
- Single-kind and mixed atomic batch create/update
- Copy acceptance criteria from a TODO
- Markdown/wiki ingest and requirements document generation
- Requirement layer list/create/update
- Effective requirements resolution
- Recovery planning, application, and status lookup

## Implementation gaps intentionally surfaced

The complete Web subsystem still needs Web client/view-model coverage for the richer
QBrain models. Preview-before-write for ingest/layer impact and a searchable audit
history are proposed UX capabilities whose dedicated server endpoints do not exist in
the inspected QBrain controller. The wireframes label those as proposed rather than
presenting them as current behavior. Recovery does not repair mappings, delete rows, or
carry notes/criteria/scope fields; the UI must not imply that it does.

## Asset inventory

- `00-subsystem-map.svg` — information architecture and shared rules
- `01-overview.svg` — health, coverage, recent activity, and quick actions
- `02-catalog.svg` — filtered requirement catalog with bulk selection
- `03-requirement-editor.svg` — structured editor with Markdown and traceability
- `04-traceability-matrix.svg` — FR → TR → TEST coverage and gap repair
- `05-layers-effective.svg` — current layer and scope-based effective result
- `06-layer-editor.svg` — editable layer metadata and current effective view
- `07-recovery-plan.svg` — caller payload and QBrain dry-run actions
- `08-recovery-applied.svg` — stored run, item actions, replay, and key conflict
- `09-documents.svg` — direct Markdown/wiki ingest and document generation
- `10-audit-history.svg` — explicitly proposed general audit API and target UX
- `11-system-states.svg` — empty, loading, disconnected, stale, and denied states

## Storyboards

The Asset Reviewer manifest defines these ordered sequences:

1. Create and trace a functional requirement.
2. Select and inspect requirement layer scope.
3. Dry-run, apply, and safely replay a recovery payload.
4. Ingest and generate requirements documents.
5. Review degraded states and the proposed audit gap.
