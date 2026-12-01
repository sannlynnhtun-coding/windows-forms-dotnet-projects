# Data Model: Collection and Practice Workflows

**Date**: 2026-12-01 | **Authority**: [spec.md](spec.md), current application adapters, and existing schema resources. This describes durable ownership; it is not a migration script.

## Collection control data

| Entity | Fields / identity | Relationships and validation |
| --- | --- | --- |
| PracticeTitle | id, exactTitle, categoryId, milestone, plannedHost, implementedHost, workflow, entryAction, projectPath, instructionsPath, status, blockedReason, evidencePaths, reuseReference | Unique ordered IDs 1â€“100; verbatim matrix title; category/range must agree; implemented project required for In progress/Accepted |
| ApplicationMapping | host, project, workflow owner, source evidence, gaps, verified date/revision | Many titles may map to a host; every title keeps its own scenario; a reused name alone is insufficient |
| Milestone | M1â€“M7, category, first/last ID, expected count, accepted count | Accepted count derived from title statuses; close only when all assigned titles have evidence and all applicable gates pass |
| AcceptanceEvidence | titleId, scenario, revision, environment, fixture version, inputs, expected, observed, check result, output references, date, limitations | Positive/invalid/failure and restart/persistence as applicable; skipped is distinct from pass; paths exist; no secrets or personal records |
| PracticeDataset | host, workspace, branchId, fixture version, marker, data/output paths | Workspace owner validates containment and marker before reset; synthetic only; backup retained on confirmed reset |

Status transitions: Planned -> In progress after a real owner and implementation path exist; either state -> Blocked with reason; Blocked -> previous active state after the dependency is resolved; In progress -> Accepted only after title and repository checks. A regression returns Accepted -> In progress or Blocked with evidence explaining why. Do not erase historical evidence. No automatic promotion from a passing inventory audit.

## Existing M1 durable model

The five SQL resources under BusinessPracticeSystem/BusinessPracticeSystem/Shared/Database/Schema are authoritative for exact column types, indexes and constraints. Preserve these schemas; inspect actual fields before adding code.

| Aggregate / capability | Existing records and key fields | Invariants / relationships |
| --- | --- | --- |
| Workspace and scope | PracticeMarker(Host, Workspace, BranchId, FixtureVersion), Scope(ScopeId, TitleId, Dataset, Currency, TimeZoneId), SchemaVersion | Scope owns all title-specific records; TitleId 1â€“20; currencies explicit; no cross-workspace reads/writes |
| Operation replay | Operation(ScopeId, OperationId, Action, RequestHash, ResponseJson, Message, CommittedAt) | Same ID and identical fingerprint returns committed result; changed payload conflicts; ledger and business changes commit together |
| Product catalog | Product, ProductIdentifier, BookMetadata, Variant, Batch, SerializedUnit, Bin, VehicleCompatibility, JewelryRate | Product IDs/identifiers scoped; serial uniqueness and batch expiry checked; domain-specific state is not hidden in free text |
| Inventory | StockBalance, StockMovement | Product/variant/batch/serial/bin dimensions stay scoped; issues cannot overdraw; transfer balances and movement journal commit atomically |
| Sales | Sale, SaleLine, GarmentReturn | Sale references scoped operation; totals/tender/change satisfy constraints; immutable receipt snapshots retain original prices/names; cumulative return cannot exceed sold quantity |
| Orders and procurement | Party, TableOrder, WholesaleOrder, PurchaseOrder, PurchaseOrderLine, GoodsReceipt | Open table unique per scope; received <= ordered; stock receipt, journal and operation id commit together |
| Fulfillment and documents | FulfillmentOrder, Reservation, Document, DocumentPayment | No double stock allocation/dispatch; documents retain snapshot totals and payment balance; exact columns remain SQL-defined |
| Branch exchange | BranchEvent, CatalogRevision, SyncConflict | Unique origin/event and origin/sequence in scope; duplicate content no-op; changed content under same identity rejected; unresolved concurrent revisions require explicit decision |

Money uses existing checked integer minor-unit/scaled representations at rest and existing Money owner rounding at boundaries; quantities follow existing scaled precision and unit restrictions. Keep currency/unit labels with every calculation. Never use binary floating point for persisted business totals.

### State transitions to enforce

- Sale: editable cart -> validated confirmation -> committed immutable receipt. Invalid/failed confirmation makes no partial sale; uncertain response retries the same operation fingerprint.
- Restaurant TableOrder: Open -> Settled; settling references the receipt and releases only that table, in one commit.
- WholesaleOrder: Draft -> Ready -> Dispatched; payments remain between zero and total and dispatch consumes stock once.
- PurchaseOrder: Draft -> Ordered -> PartReceived -> Received -> Closed; incremental receiving cannot exceed remaining quantity.
- FulfillmentOrder: Imported -> Picked -> Packed -> Dispatched; Reservation: Active -> Consumed on dispatch, or Released by a supported cancellation path. Reject skipped stages, stale revisions and repeated stock effects. Reservation release must not invent an unsupported order state.
- Document: Invoice or Receipt is an immutable snapshot, not an editable status record. DocumentPayment appends positive payments linked to the document and operation; total payments cannot exceed the invoice balance. Receipt links the payment/invoice and retry returns the existing document.
- SyncConflict: Pending -> Resolved with a resolution revision; immutable historical receipts do not change when catalog conflicts are resolved.

## Domain models for later category entry designs

| Milestone | Required aggregates and relationships | Entry validation and state obligations |
| --- | --- | --- |
| M2 | Student/admission, course/enrollment, borrower/copy/loan, attendance, assessment/grade, fee/payment, room/bed allocation, route stop, teacher timetable, award, alumni RSVP, citation, lab asset loan | Unique identities; capacity/last-place conflict; active loan exclusivity; fee arithmetic; teacher/room overlap; save/reopen |
| M3 | Fictional person or animal/owner, visit, provider appointment, lab result/unit, blood unit/expiry, optical record, supplied prescription/schedule, ward/bed, fixture claim | Record identity isolation; expired stock unavailable; occupied beds/provider overlaps rejected; supplied regimen recorded without clinical recommendations |
| M4 | Resource, time interval/seat/trip, reservation, cancellation, deposit/balance, vehicle/rental, property/lease, check-in, membership, laundry order, parcel event | Confirm/cancel/release transitions; half-open intervals [start,end) for new reservations; adjacent slots allowed; exclusive resource conflicts checked atomically |
| M5 | Supplied payroll/shift/leave, budget/expense, fictional account/transfer, loan schedule, journal/line, task/deal/ticket, visitor/contact, room reservation, archived file, asset/depreciation, reimbursement | Debit/credit balance; atomic transfers; no duplicate reimbursement; principal schedule sums exactly; approved overlap policies and real archive output |
| M6 | Tool-specific settings/history, input/output artifact, protected vault entry, local peer/session/transfer, backup manifest | Tool-owned state; explicit user destinations; protected secrets excluded from logs; real output verification; accepted file hash and disposable restore target |
| M7 | Game-owned board/world, input, score, timer/seed, terminal state | Ready -> Playing -> Won/Lost/Draw as applicable; terminal input cannot change score; restart resets state deterministically |

These are bounded aggregate requirements, not permission to invent cross-category shared business DTOs. Later category task generation requires concrete fields, keys, state guards, fixtures and tests for every title in that category, plus verified dependency choices; see the roadmap entry gates.
