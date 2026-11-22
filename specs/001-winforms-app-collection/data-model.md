# Data Model — Collection Metadata and M1

**Status**: Design, not implemented schema. Original database schemas are unchanged. New SQLite tables are created by explicit scripts, not EF migrations.

## Collection metadata (tracked JSON, not an application database)

- **TitleEntry**: id (integer 1–100), exactTitle, categoryId (1–7), milestone (M1–M7), plannedHost, implementedHost (nullable until created), workflow, entryAction, projectPath, instructionsPath, status, blockedReason, evidencePaths, reuseReference. Planned paths are explicitly labelled planned and are not required to exist yet. Once In progress, implementedHost/projectPath must exist; Accepted requires implemented entry, instructions and evidence.
- **ApplicationEntry**: name, project, solution, startupForm, targetFramework, runtimeIdentifier (optional), validationProfile. Extend migration-projects.json with optional runtime metadata; do not repurpose originalNamespace or silently change legacy defaults.
- **AcceptanceEvidence**: titleId, date, sourceCommit, Windows/SDK/provider/package versions, dataset reference, scenario, expected/observed result, automated/manual distinction, pass/fail/skipped, reason and artifact paths. A skipped required scenario prevents Accepted.
- **Milestone progress**: derived counts by TitleEntry.status, not manually maintained competing totals.

## Storage representation and invariants

New M1 records are scoped by ScopeId, a stable string `title-<two-digit id>/<dataset>`; title 20 additionally carries BranchId. Each new host has one local database per workspace. Foreign keys include scope so references cannot cross practice titles. Reference identifiers are GUIDs unless an imported external reference is explicitly stated. Use UTC timestamps plus captured local BusinessDate and configured TimeZoneId; fixtures use UTC and fixed dates. Branch A and B must have distinct persisted IDs, not random IDs regenerated each startup.

Currency is one configured ISO currency per scope; fixture currency is USD with two decimal places. Amounts are integer minor units, nonnegative except explicitly signed balances. Catalog unit prices use integer ten-thousandths of currency; quantities use integer thousandths of a unit. Whole-item, variant, serial and IMEI workflows require multiples of 1,000. Weights may use three decimal places. Calculations use checked decimal arithmetic, round each completed line to two places AwayFromZero, then sum rounded lines. Rates are decimal values stored as invariant-culture text with explicit unit; never use SQLite REAL for money. Reject overflow, more precision than supported, zero/negative quantities and negative prices.

## M1 entities

| Entity | Key fields / relationships | Validation / invariants |
| --- | --- | --- |
| Scope | ScopeId; titleId; dataset name; currency; timeZoneId | Unique scope; valid title and configuration; isolated fixtures |
| Product | ScopeId + ProductId; SKU; name; unit; unitPriceScaled; category; active; revision; reorderQuantityScaled nullable | SKU unique per scope, nonempty name/unit; nonnegative price/threshold; inactive product not sold |
| ProductIdentifier | ScopeId + identifierType + value; ProductId | Barcode is trimmed text preserving leading zeros; SKU/serial/IMEI normalized uppercase where appropriate; unknown identifier fails lookup |
| BookMetadata | ScopeId + ProductId; ISBN optional; title; author; publisher optional | One metadata row per book product; title/author required; book sales still reference Product and stock |
| Variant | ScopeId + VariantId; ProductId; size; color | Required size/color for garments; combination unique for product |
| Batch | ScopeId + BatchId; ProductId; batchNumber; expiryDate | Batch number unique per product; expired when expiryDate < BusinessDate; same-day expiry is usable in practice fixture |
| SerializedUnit | ScopeId + serialKind + serialValue; ProductId; state; SaleId nullable | SerialKind is Serial or IMEI; IMEI is 15 digits with check-digit validation; available -> sold once; unique identity; linked to exact sale |
| Bin | ScopeId + BinId; code; label | Unique bin code per scope; warehouse transfers require distinct bins |
| StockBalance | ScopeId + ProductId + VariantKey + BatchKey + BinKey + BranchId; quantityScaled | Optional dimensions use explicit sentinel keys, not nullable uniqueness loopholes; quantity >= 0 |
| StockMovement | ScopeId + MovementId; OperationId; Product/dimension keys; signed quantity; movementKind; recordedAt | Append-only; receive/produce/sell/return/transfer; both transfer legs and balances commit together |
| Sale | ScopeId + SaleId; OperationId; BusinessDate; BranchId; currency; grossMinor; taxMinor; totalMinor; tenderMinor; changeMinor; sourceOrderId nullable | Tender >= total for cash checkout; all amounts derived server-side from selected policy inputs; immutable completed sale |
| SaleLine | ScopeId + SaleId + lineNumber; ProductId; Variant/Batch/Serial refs; name/unit/quantity/price snapshots; supplied charges; lineTotalMinor | Preserve historical values even after catalog edits; stock quantities and lines match |
| Return | ScopeId + ReturnId; OperationId; SaleId; lineNumber; quantityScaled; refundMinor | Garment return only against committed sale; cumulative returns cannot exceed sold quantity; prorated rounding with final return capped to remaining line refund |
| TableOrder | ScopeId + OrderId; tableCode; state; revision; lines with product/quantity/price snapshots; SaleId nullable | One open order per table; Open -> Settled; editing requires current revision; settlement creates one sale atomically |
| Party | ScopeId + PartyId; type customer/supplier/vendor; reference; name; revision | Type-specific use; reference unique per type; no real personal data in fixtures |
| WholesaleOrder | ScopeId + OrderId; customerId; externalRef; state; revision; item lines; totalMinor; amountPaidMinor | Draft -> Ready -> Dispatched; dispatch once; quantities bounded by stock; balance = total - paid; no credit underwriting |
| PurchaseOrder | ScopeId + PurchaseOrderId; supplierId; state; revision; expected lines; received totals | Draft -> Ordered -> PartReceived -> Received; Closed may be selected explicitly only with remaining quantities shown |
| GoodsReceipt | ScopeId + GoodsReceiptId; OperationId; PurchaseOrderId; received lines | Receipt quantities positive and <= remaining ordered; receipt lines, stock, order totals change in same transaction |
| JewelryRate | ScopeId + RateId; date; supplied price per gram for specified purity; purity label | No live rate inference; only explicitly entered price/purity combination is used; rate saved in bill snapshot |
| VehicleCompatibility | ScopeId + ProductId + make + model + yearFrom + yearTo | Inclusive year bounds; reversed ranges rejected; multiple mappings allowed |
| FulfillmentOrder | ScopeId + externalStore + externalOrderId; sourceHash; lines; state; revision; Sale/dispatch reference | Imported -> Picked -> Packed -> Dispatched; identical import is no-op; same identity with changed payload rejected; pick reserves stock; dispatch consumes reservation once |
| Reservation | ScopeId + ReservationId; externalOrder key; dimension refs; quantityScaled; state | Available = balance minus active reservations; checkout and dispatch respect reservation; pick validates all lines atomically |
| Document | ScopeId + DocumentId; OperationId; kind invoice/receipt; party snapshot; currency; immutable lines/totals; payment reference nullable | Invoice -> PartPaid -> Paid via payments; receipt ties to one payment; output regenerated from snapshot; no arbitrary recalculation from catalog |
| DocumentPayment | ScopeId + PaymentId; OperationId; DocumentId; amountMinor; paidAt | 0 < amount <= outstanding; payment and receipt snapshot commit together; no simulated bank call |
| Operation | ScopeId + OperationId; action; canonicalRequestHash; resultKind; response snapshot; committedAt | Unique request identity for every mutation; same action/hash replay returns original outcome; different payload is InvalidData; created with business writes in same transaction |
| BranchEvent | ScopeId + originBranchId + eventId; sequence; kind; businessId; payloadHash; payload; timestamp | Immutable and unique origin sequence/event identity; movement is owned by origin branch; import never generates a new copy of an existing event |
| CatalogRevision | ScopeId + ProductId + revisionId; parentRevisionIds; snapshot; originBranch | Concurrent revisions of common parent create Conflict rather than overwrite; resolution joins both parents |
| SyncConflict | ScopeId + ConflictId; productId; two revision refs; state; resolvedRevisionId nullable | Pending -> Resolved only by explicit selected/revised snapshot; no last-write-wins |
| SchemaVersion / PracticeMarker | version; appliedAt; host/workspace ID; fixture version | Initial creation only in a new or verified practice workspace; ordered upgrades transactionally after backup; reset never targets legacy db |

Nonessential optional dimensions are absent from title-specific UI rather than shown as technical keys. Shared capability contracts hide database representations from forms.

## Mutable revisions

Product, Party, TableOrder, WholesaleOrder, PurchaseOrder and FulfillmentOrder have a positive integer revision starting at 1. Every successful content/state/receipt/payment mutation increments its owning revision once within the transaction; replay increments nothing. Read/lookups return the revision. Draft editors submit expectedRevision and updates compare it before writing; a stale value is InvalidData with refresh guidance. Checkout cart lines include selected ProductId and priceRevision; a changed Product.revision requires a refreshed, confirmed request rather than silent repricing. Product balance changes alone do not change priceRevision; catalog edits do. Immutable Sale, movement, payment and document snapshots have no editable revision. Title-20 causal CatalogRevision IDs remain separate from these local optimistic-concurrency integers.

## Transaction boundaries

1. **Sale**: load Operation/replay; validate snapshots and available stock; persist header/lines; update balances/serial state; append movements and title-20 event if applicable; persist Operation response; commit. No UI or PDF export occurs inside this transaction.
2. **Receipt/return/transfer**: validate current state and quantities; write operation record, movements, affected balances and linked order/return state together. For title 20, ReceiveBranchStock includes its StockReceived event in that same commit. Catalog mutations in title-20 scope update Product/identifier state and local revision, append CatalogRevision/CatalogRevised event, and record Operation result atomically. A transfer preserves summed quantity across the two bins.
3. **Table settlement / wholesale dispatch / fulfillment transitions**: compare expected revision/state in the write transaction; no already-settled or dispatched mutation; active reservations are consumed only by their owner.
4. **Import**: parse/validate file before opening the write transaction, then enforce all scoped identities and apply the batch atomically. Invalid envelope or a changed duplicate event rejects the entire batch. Catalog conflicts are recorded outcomes, not parser failures. Reimport is idempotent.
5. **Document payment**: validate balance, record payment and receipt snapshot in one transaction; actual PDF export is a separate read-only action. Failure to publish a PDF does not erase payment or invite payment retry.
6. **Cancellation/commit uncertainty**: precommit cancellation rolls back; once committed, operation replay returns the committed result. Read-only work may be cancelled without changing data. SQLite busy/locked after bounded timeout is a SystemError with retry guidance, never an expected business validation error.

## Ownership and dependencies

Business title policies live in their workflow, including expiry, jewelry pricing, garment returns, warehouse transfers, compatibility and order transitions. Shared/Catalog owns product lookups and shared catalog mutations; Shared/Stock owns balance/reservation mechanics with caller-supplied transaction; Shared/Money owns checked arithmetic/rounding; Shared/Documents owns rendering immutable document snapshots; Shared/Database owns connections/schema. Feature DTOs remain in owning <Workflow>Models.cs and are not storage entities. No domain/database entities live in forms or unrelated feature folders.

## Later category models

Use the collection-level entities above throughout. Domain models for M2–M7 are explicitly sequenced in collection-roadmap.md: students/capacity/loans, fictional patient records, exclusive-resource reservations, ledger/shift/expense records, real utility work items, and deterministic game state. They do not share M1 database tables or require M1 schema changes. Expand those models at each category design gate before generating that category's implementation tasks.
