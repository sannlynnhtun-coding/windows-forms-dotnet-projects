# Local File, Import and Exchange Contract

**Scope**: M1 titles 17, 19, 20 plus shared sample/reset boundaries. These are real local operations; no hosted storefront/carrier/sync service is promised.

## Adopted M1 wire format

Adopt the explicit version-1 order-import and branch-event fields, size limits and replay/conflict semantics in [the existing exchange contract](../../001-winforms-app-collection/contracts/business-exchange.md). This is a deliberate adoption of that interface, not of the earlier implementation plan or tasks. Before implementation, compare DTOs and five current SQL resources with that contract and retain the existing provider and scoped operation ledger.

UTF-8 JSON uses schemaVersion = 1. Reject unsupported versions before writes. Maximum input 10 MiB, 1,000 records and 100 lines per order; validate required values, positive bounded quantities, active SKU resolution and current workspace/store identity. Same external order identity and matching content is a no-op; different content under that identity conflicts. Order prices come from the scoped catalog at first import. Reserve/pick/pack/dispatch must commit their state/stock effects once. Invalid or conflicting input leaves the whole import unchanged.

Branch event identity is scope + origin branch + event ID with unique origin sequence. Preserve origin while forwarding, ignore exact replay and reject changed content at the same identity. Concurrent catalog revisions create a Pending conflict, resolved explicitly with a new revision. Never rewrite historical receipt prices. Exchanges use two marked local workspaces and distinct branch IDs; they do not claim a live multi-branch cloud service.

## Output and workspace boundaries

PDF documents use existing PDFsharp support and immutable business snapshots with labelled fixture payments, currency/units and supplied rates. Write to a staged file then publish only after successful generation; locked/missing destinations return actionable failure and leave any previous file intact. Opening the PDF and comparing line totals is required evidence; merely checking a filename is insufficient.

Import content cannot specify executable commands, database credentials, workspace roots or arbitrary export destinations. User-selected file paths are validated separately. Reset/create must never touch an unmarked or non-practice store. Backups use shared TursoDb and application-owned destination/staging policy. Reject known unsupported apostrophe destinations under the current provider limitation before writing; keep the previous artifact on failure. A backup is accepted only after restoring it to an isolated disposable target and checking expected records.

## Acceptance examples

1. Import two fixture orders, retry the identical file and verify one set of orders/reservations; changed content for the same external ID fails atomically.
2. Export/import events A -> B -> A and replay; stock and sales counts do not double. Concurrent catalog edits create a visible conflict and explicit resolution converges.
3. Generate an invoice/receipt and inspect content; choose an inaccessible/locked output and verify no false success or truncated prior artifact.
4. Cancel reset or use an unmarked location and verify no data changes; restore an actual backup into a separate disposable target.
