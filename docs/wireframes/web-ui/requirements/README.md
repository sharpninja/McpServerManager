# Requirements Management wireframe set

## Purpose

This set defines a complete Requirements Management subsystem for the McpServer Web project. The visual language follows the current Web shell: dark Primer-style header, workspace scope control, dense left navigation, Box panels, labels, compact tables, and green primary actions.

## Proposed routes

- `/requirements` — overview and quality summary
- `/requirements/catalog` — Functional, Technical, and Test requirement catalog
- `/requirements/{kind}/{id}` — requirement view/edit
- `/requirements/use-cases` — QBrain use-case catalog and Realizes coverage
- `/requirements/use-cases/{id}` — aggregate editor for actors, flows, steps, links, and lifecycle
- `/requirements/use-cases/{id}/diagram` — persisted UML graph canvas plus Mermaid/PlantUML and sequence views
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
- Use cases: workspace-scoped CRUD, approval, product membership, actors, ordered
  flows/steps, special requirements, extension points, and FR `Realizes` links.
- Use-case diagrams: persisted schema-v1 UML graphs with system boundary, actor/use-case
  nodes, association/include/extend/generalization edges, and Mermaid/PlantUML export.
  Sequence diagrams are generated from the use-case aggregate.
- QuadBrain generation: the workspace-token-authenticated OpenAI-compatible
  `POST /v1/chat/completions` surface supplies blank-form identifier candidates; Web
  remains responsible for format validation, collision detection, and confirmation.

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
- Requirement IDs are user-editable during creation. A blank ID pauses requirement
  creation while the Web client asks the existing QuadBrain OpenAI-compatible service
  (`POST /v1/chat/completions`) to create a canonical candidate from the requirement
  kind, title, workspace, and scope context. The Web client validates the returned
  shape and uniqueness, displays it as editable, and creates only after confirmation.
- Traceability gaps are actionable from the matrix without losing filter context.
- Traceability presents structured acceptance-criteria completion and related use cases
  beside FR → TR/TEST mappings instead of treating these as separate silos.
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
- Use-case CRUD, FR Realizes links, Realizes coverage, actors, flows/steps, approval,
  product membership, persisted UML graphs, and Mermaid/PlantUML diagrams

## Implementation gaps intentionally surfaced

The complete Web subsystem still needs Web client/view-model coverage for the richer
QBrain models. Preview-before-write for ingest/layer impact and searchable general
audit history are proposed UX capabilities whose dedicated server endpoints do not
exist in the inspected QBrain controllers. Blank-ID generation uses the existing
QuadBrain chat-completions service and therefore does not require a new requirements
endpoint. Recovery does not repair mappings, delete rows, or carry notes/criteria/scope
fields; the UI must not imply that it does.

## Review clarifications

- **What is the subsystem vision?** One workspace-scoped Web console over QBrain for
  authoring FR/TR/TEST records, structured acceptance criteria, use cases, UML and
  sequence diagrams, traceability, layers, documents, and exceptional recovery.
- **Why does Recovery exist?** It restores verified FR/TR/TEST rows after data loss,
  malformed migration, synchronization failure, or store repair. Catalog CRUD is the
  normal editing path. Dry-run plus atomic apply prevents a partial restoration, while
  idempotency makes operator retries safe.
- **Why propose Audit?** Operators need a QBrain-authored answer to who changed what,
  when, in which workspace, and whether it succeeded across CRUD, ingest, layers,
  diagrams, generation, and recovery. Browser-derived history is not authoritative;
  QBrain needs a durable cross-operation event query endpoint.
- **How does blank requirement ID work?** The user may type an ID. If blank, the Web
  client sends the kind/title/workspace/scope context to QuadBrain through
  `POST /v1/chat/completions` and asks it to create one canonical identifier only. The
  client validates the kind-specific identifier shape and checks QBrain for collision,
  shows the generated ID as editable, then calls the normal requirement-create API
  with the confirmed ID.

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
- `12-use-case-catalog.svg` — native QBrain use-case list and Realizes coverage
- `13-use-case-editor.svg` — use-case aggregate, actors, flows, steps, and FR links
- `14-use-case-diagram.svg` — persisted UML canvas and diagram export modes

## Storyboards

The Asset Reviewer manifest defines these ordered sequences:

1. Create and trace a functional requirement.
2. Manage use cases, Realizes links, and UML/sequence diagrams.
3. Select and inspect requirement layer scope.
4. Dry-run, apply, and safely replay a recovery payload.
5. Ingest and generate requirements documents.
6. Review degraded states and the proposed audit gap.
