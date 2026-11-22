# M1 File Exchange Contracts

These are real local files and real transactional imports. There is no storefront/carrier API or cloud sync. File dialogs and confirmations belong in WinForms; parsing, scoped validation, operation replay and persistence belong to the workflow service. UTF-8 JSON, schemaVersion = 1; unknown schemaVersion is rejected with an actionable message. Unknown fields may be ignored, but required fields, kinds and values must validate before any write. Max file 10 MiB, max 1,000 records, max 100 lines per order; files above limits fail without partial import. File content never supplies executable code, connection strings, arbitrary output destinations, or workspace roots.

## Order import (title 17)

Envelope fields: schemaVersion integer; storeId nonempty string <= 80 characters; orders array. Each order: externalOrderId nonempty <= 80; orderedAt ISO 8601 UTC; lines array of { sku string, quantity decimal }. SKU <= 80 and quantity > 0 with <= 3 fractional places. Each line must resolve to one active catalog product in the current scope. Unit prices are captured from that scope's catalog at first import and stored with the order; external prices are not trusted. Same SKU lines are merged with checked quantity arithmetic before reservation. Every parsed order must have at least one line.

Example:

```json
{
  "schemaVersion": 1,
  "storeId": "fixture-shop",
  "orders": [
    {
      "externalOrderId": "ORDER-001",
      "orderedAt": "2026-11-23T09:00:00Z",
      "lines": [{ "sku": "PEN-BLUE", "quantity": 2 }]
    }
  ]
}
```

Identity is ScopeId + storeId + externalOrderId. Compute a canonical SHA-256 hash of the normalized semantic order: invariant values and sorted SKU lines, not source whitespace/property order. Identical replay is counted as unchanged and cannot create another order; same identity with changed semantic content rejects the batch, requiring a new external order reference. Unknown SKU or malformed record rejects the batch. Import all new records and operation response in one transaction. Return imported/unchanged counts and order identities, with no stock change until Pick.

Pick atomically reserves all lines; insufficient available stock leaves order Imported. Pack requires Picked; Dispatch requires Packed and consumes the reservations exactly once. A sample carrier reference is labelled simulated. Retry with the original OperationId returns the original transition outcome.

## Branch exchange (title 20)

Envelope fields: schemaVersion; exchangeId GUID; sourceBranchId persisted GUID; events array. Each event: eventId GUID; originBranchId GUID; sequence positive integer; kind (`SaleCommitted`, `StockReceived`, `CatalogRevised`, `CatalogConflictResolved`); businessId GUID; occurredAt UTC; payload; payloadHash. The origin sequence is unique per branch and strictly increasing when generated. Export re-emits original origin identity for imported events; never changes origin/eventId on forwarding. The destination records an event only once.

SaleCommitted payload: saleId, currency, businessDate, immutable sale lines, total/tender/change minor-unit amounts, and stock movement IDs/quantities. StockReceived payload: movementId, productId, quantityScaled and reason. CatalogRevised payload: productId, revisionId, parentRevisionIds, and product snapshot. CatalogConflictResolved payload adds conflictId and both conflicting parent revisions. IDs, scaled fields and money use data-model.md. Every referenced product snapshot must already exist or appear as a preceding valid catalog event in the envelope; reject missing dependencies without partial writes.

Hash the canonical event payload with sorted object property names, original array order, UTF-8, invariant integers/decimals, and no insignificant whitespace. Export/import use the same serializer. A repeated event identity/sequence with a different hash rejects the batch; identical events are unchanged. SHA-256 detects corruption/identity mismatch; it does not authenticate an untrusted partner, and files are restricted to trusted synthetic practice datasets.

Local ReceiveBranchStock, RecordBranchSale and title-20 catalog-maintenance actions append their corresponding event and Operation result in the same transaction as the committed stock/sale/catalog fact. Failed or cancelled transactions emit no event. Imported events are not re-emitted with new IDs.

Branch-owned stock/sale events affect that branch's replicated ledger only. They cannot spend another branch's stock; the UI shows per-branch and summed balances. A sale mutation is allowed only for the local BranchId, with a local transaction enforcing nonnegative available stock. Replaying or forwarding events must not reduce balances twice. This is a two-branch practice exchange, not a live inventory reservation service.

For catalog edits, a revision descends from its parent revisions. Two different children of the same known revision are a Pending conflict; neither silently wins in the merged view. Existing last accepted snapshot remains visible with a conflict warning and edits blocked until explicit resolution. Resolve selects or edits a snapshot, creates a new revision whose parents are both conflicting revisions, and emits CatalogConflictResolved. Importing that descendant resolves the conflict consistently. No timestamp-based last-write-wins or implicit merging is permitted.

Import result returns added/unchanged/conflict counts and pending conflict IDs. Parse/hash/version/identity failures reject all changes. Well-formed concurrent catalog edits are committed as Pending conflicts along with unrelated valid events. Existing historical sales remain immutable under a catalog resolution.

## Output publishing and failure

Export to a temporary file in the explicitly chosen destination directory, flush/close it, then rename to the requested filename. An existing file requires a UI overwrite confirmation; failure leaves existing data intact and removes temporary output when possible. Import file read failure changes nothing. Database commit failure rolls back the entire batch. Cancellation after commit recovers the recorded operation response; retry keeps the same OperationId and does not duplicate records.

## Required contract tests

- Order file example imports once; reordered JSON properties/whitespace replay unchanged; changed quantity under same identity is rejected.
- Missing SKU, duplicate incompatible event, malformed date, invalid version and oversized file all fail with no partial import.
- Pick/pack/dispatch guards and reservation consumption are verified against a disposable real SQLite store.
- Two workspaces with distinct branch IDs exchange sales both directions; replay and forwarding preserve counts and exact per-branch balances.
- Concurrent catalog edits produce Pending conflict; explicit resolution converges after exchange and historical receipt totals do not change.
- Interrupted/locked output preserves an existing export; database/file access failures return actionable messages.
