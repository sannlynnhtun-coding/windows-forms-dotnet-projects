# M1 In-Process UI and Action Contracts

No HTTP or controller layer is introduced. Every title is an explicit menu entry with the exact display title from the capability matrix. The owner path is Features/Business/<Workflow>/; its Show action opens the starting screen and subsequent steps stay with the owner. Common catalog maintenance belongs to Features/Catalog/CatalogMaintenance, and fixture creation/reset belongs to Features/Practice/PracticeSetup. The home shell displays registered entries explicitly, not by reflection.

## Calling convention

Each listed action has one <Workflow><Action>Service with exactly one public method named <Action>, returning <App>.Shared.Result<<Action>Response> and receiving its immutable <Action>Request. Request/response records are named individually and stored in that owner's <Workflow>Models.cs. Use Add<Action>Feature() explicit registrations and workflow screen registrations before dependent action registration. Follow existing interface usage; do not invent I-prefixed interfaces for symmetry.

Mutating requests include ScopeId, OperationId (GUID generated once when the user starts the submission), expectedRevision where a mutable draft is edited, and the action-specific fields below. Read requests include ScopeId and their filters. All requests include CancellationToken only as a separate method parameter with default value, not a persisted field; audit support for the optional parameter must be verified rather than weakening the Result-return rule. Show actions take title scope; the service returns starting view data and the WinForms entry point creates/binds the form, never a Form returned from the service. Every request has a specifically named record even if empty. Money, quantity and identifier validation follow data-model.md.

Table fields define minimum action payloads; the applicable operation uses only its relevant fields. For example Receive actions use item/quantity identifiers, Get actions use the stated filter, and Complete...Sale uses cart lines and tender. The new shared capability models are separate from these workflow records; do not reuse a sale DTO across title owners.

## Title owners and actions

| Title ID | Workflow | Exact action identifiers | Input data | Successful response data |
| --- | --- | --- | --- | --- |

| 1 | SupermarketCheckout | ShowSupermarketCheckout; CompleteSupermarketSale | Product/quantity lines; supplied tax; tender | Persisted receipt, totals/change, updated stock |
| 2 | PharmacyStock | ShowPharmacyStock; SavePharmacyMedicine; ReceivePharmacyBatch; DispensePharmacyBatch; GetPharmacyExpiryList | Medicine product; batch number/expiry; positive quantity; tender for dispensing | Medicine/batch identity, dispensing receipt and batch balance; expiry list |
| 3 | RestaurantOrders | ShowRestaurantOrders; SaveRestaurantTableOrder; SettleRestaurantTable | Table code; lines and price snapshots; expected order revision; tender | Open order or settlement receipt; other tables unchanged |
| 4 | CafeBilling | ShowCafeBilling; CompleteCafeSale; GetCafeDailySales | Cart lines; tender; requested business date for summary | Persisted receipt or daily count, revenue and receipt references |
| 5 | BakeryShop | ShowBakeryShop; ReceiveBakeryProduction; CompleteBakerySale; GetBakeryDailySales | Product/quantity lines; production reference; tender; summary date | Production receipt, sale receipt and stock balance; stored daily total |
| 6 | ElectronicsStock | ShowElectronicsStock; ReceiveElectronicsUnit; SellElectronicsUnit; GetElectronicsSerial | Product and serial; tender; serial lookup text | Unit identity and availability, receipt, or serial history |
| 7 | WarehouseControl | ShowWarehouseControl; ReceiveWarehouseStock; TransferWarehouseStock; IssueWarehouseStock; GetWarehouseBalances | Product; quantity; source/destination bins; reason/reference | Both bin balances and movement reference; total stock conserved on transfer |
| 8 | WholesaleDistribution | ShowWholesaleDistribution; SaveWholesaleOrder; DispatchWholesaleOrder; RecordWholesalePayment; GetWholesaleBalance | Customer; bulk lines; order ID and expected state; payment amount | Order/dispatch reference, stock result and remaining customer balance |
| 9 | GarmentSales | ShowGarmentSales; SaveGarmentVariant; CompleteGarmentSale; ReturnGarmentItem | Style, size, color; quantity; tender; original sale line for return | Variant identity; receipt or refund; variant-specific stock balance |
| 10 | HardwareBilling | ShowHardwareBilling; CompleteHardwareSale | Product lines with unit and positive quantity; tender | Receipt with preserved units, total and stock result |
| 11 | MobileImei | ShowMobileImei; ReceiveMobilePhone; SellMobilePhone; GetMobileImeiHistory | Product; normalized 15-digit valid IMEI; tender; lookup identifier | Available/sold unit status, exact sale receipt and history |
| 12 | BookstoreSales | ShowBookstoreSales; SaveBookstoreBook; ReceiveBookstoreStock; CompleteBookstoreSale; GetBookstoreSales | Book metadata and product reference; quantities; tender; date filter | Catalog result, stock receipt, sale receipt or filtered sales |
| 13 | JewelryBilling | ShowJewelryBilling; SaveJewelryRate; CompleteJewelrySale | Supplied dated rate/purity; weight in grams; making charge; optional supplied tax percentage; tender | Bill itemizing snapshotted weight/rate/charges, date and total |
| 14 | StationeryStock | ShowStationeryStock; SetStationeryReorderLevel; ReceiveStationeryStock; IssueStationeryStock; GetStationeryLowStock | Product; threshold or receipt/issue quantity; movement reference | Persisted threshold or balance; products with balance < threshold |
| 15 | SpareParts | ShowSpareParts; SavePartCompatibility; ReceiveSparePart; FindCompatibleParts; CompleteSparePartSale | Product and vehicle make/model/inclusive year range; quantities; tender | Compatibility mappings/search results, stock receipt or sale receipt |
| 16 | GroceryScanning | ShowGroceryScanning; ResolveGroceryBarcode; CompleteGrocerySale | Barcode text retaining zeros; quantity or measured weight; tender | Resolved item/cart details or receipt; unknown barcode changes no cart |
| 17 | OrderFulfillment | ShowOrderFulfillment; ImportFulfillmentOrders; PickFulfillmentOrder; PackFulfillmentOrder; DispatchFulfillmentOrder | Validated file path; external order ID; expected state/revision | Import counts, reservation/pick, packed status or simulated carrier dispatch record |
| 18 | SupplierProcurement | ShowSupplierProcurement; SaveProcurementSupplier; CreateProcurementOrder; ReceiveProcurementGoods; GetProcurementOutstanding | Supplier fields; product/quantity/price lines; purchase order and receipt lines | Supplier/order identity, receipt and stock changes, remaining quantities |
| 19 | InvoiceDocuments | ShowInvoiceDocuments; CreatePracticeInvoice; RecordInvoicePayment; ExportInvoicePdf; ExportReceiptPdf | Party snapshot; item lines and supplied tax; payment; document ID and explicit destination | Immutable invoice/payment/receipt reference or published PDF path |
| 20 | BranchExchange | ShowBranchExchange; ReceiveBranchStock; RecordBranchSale; ExportBranchExchange; ImportBranchExchange; GetBranchConflicts; ResolveBranchConflict | Local branch receipt product/quantity/reference or sale lines/tender; file destination/source; selected catalog conflict snapshot | Stock receipt or sale receipt; exported/import counts; scoped balances; explicit conflict/resolution |

## Common maintenance and practice setup

- CatalogMaintenance owns ShowCatalogMaintenance, SavePracticeProduct, SavePracticeBarcode and GetPracticeProducts. SavePracticeProduct takes scope, operation ID, optional product ID and expected revision, SKU/name/category/unit, price, active flag. Response returns product ID/revision. SavePracticeBarcode takes product ID, identifier kind and text; duplicate value mapped to a different product fails. GetPracticeProducts takes search text/category/active filter; returns product lookup snapshots. Domain-specific properties such as batch expiry, garment size or vehicle compatibility remain with their title owner.
- PracticeSetup owns ShowPracticeSetup, CreatePracticeWorkspace and ResetPracticeWorkspace. Create takes workspace name, fixed fixture version and selected title scope; returns created path and fixture summary. Reset takes existing practice workspace marker and confirmation token from a modal preview; no arbitrary database path. Its response confirms the new fixture version and paths affected. Cancellation or rejected confirmation makes no change.
- PartyMaintenance is a required independent workflow under Features/Catalog/PartyMaintenance for title 8/18 customer/supplier editing; shared Party lookups have an explicit Shared/Catalog owner and their own contracts. The exact party actions are SavePracticeParty and GetPracticeParties, with scope/type/reference/name inputs and identity/revision outputs. Do not place customer editing in procurement or procurement DTOs in wholesale.

## Result and UI behavior

- Success: immutable response snapshot, user-facing Message, and identifiers for subsequent navigation. Read Data only on successful result; display Message. Existing Result types and EnumRespType values are retained.
- ValidationError / InvalidData: required field, range, unsupported input, scope mismatch, expired medicine, invalid state or operation-ID payload mismatch. Preserve entered values; focus relevant field.
- NotFound: unknown product/order/serial/reference. No partial write or substituted record.
- DuplicateRecord: conflicting SKU/barcode/serial/IMEI or duplicate business reference; identical operation replay is Success with original result.
- SystemError: inaccessible store/output or bounded database contention. Keep the same OperationId for Retry; show a useful message without connection strings or secret paths. Do not automatically resubmit a sale after an uncertain commit.
- While an action is running, disable its submit control, allow cancellation when safe, and continue painting the screen. No synchronous Wait/Result on the UI thread. A disposed form drops progress callbacks safely.
- Catalog and title scopes are visible as business context, not technical table names. Simulated payments mean cash/tender arithmetic only; there is no processor confirmation.
- Completed receipts show reference, date, line name/unit/quantity, snapshot price, supplied tax/charges, total/tender/change. Each title's entry instructions select its isolated dataset rather than sharing another title's stock accidentally.

## Key calculations and transitions

- Checkout prices are captured and validated against selected current catalog data when committing. Show a changed-price warning and require a new confirmed request/OperationId if the submitted price revision is stale; never silently charge a changed price.
- Table order saves retain snapshot prices and a revision. Settlement consumes that saved revision once; other open tables remain editable.
- Jewelry subtotal = rounded(weight * supplied per-gram price for selected purity + making charge); tax = rounded(subtotal * supplied tax percentage / 100); total = subtotal + tax. The percentage must be between 0 and 100 and defaults to zero. Purity is descriptive and must match the supplied rate; the app does not infer purity adjustments or a live price. Preserve weight, price and charge inputs in the bill.
- Wholesale dispatch posts stock-out and invoice total once; later payments reduce balance and cannot exceed outstanding. Re-dispatch is rejected or returns the prior Operation outcome without new stock movement.
- Procurement partial receipt increases stock and received quantity together, never exceeding ordered quantity. Repeating the same operation returns the prior goods receipt.
- Invoice lines use stored price snapshots; tax uses a supplied percentage from 0–100 applied to the rounded subtotal and rounded to minor units. For every other title, including jewelry on its stated subtotal, tax defaults to zero unless explicitly entered with this same percentage calculation. No jurisdiction-specific tax is inferred.
- Low-stock uses available quantity < reorder threshold; equality is not low. Medicine expiry date equal to business date is allowed; prior dates are rejected for dispensing.
- Title 17 transitions Imported -> Picked (stock reservation) -> Packed -> Dispatched (consume reservation, record movement). No cancellation workflow is required in M1. Title 20 replicates branch-owned committed facts, never automatically selling remote stock.

Title-20 CatalogMaintenance mutations (SavePracticeProduct and SavePracticeBarcode) atomically append a CatalogRevised event with the new catalog snapshot, parent revision IDs and unique event identity in the same transaction as Product/identifier updates, integer revision increments and Operation result. ReceiveBranchStock atomically posts local stock receipt/movement, StockReceived event and Operation result. RecordBranchSale atomically posts its sale/stock movement, SaleCommitted event and Operation result. No successful local fact is omitted from exchange or sent before commit. All other title scopes omit branch events.

## Shared capability interfaces

- Shared/Database: connection factory and schema initializer create per-operation connections; no service stores controls or shares a connection across threads.
- Shared/Catalog: scoped product/party lookup and catalog mutation primitives, with independent capability contracts. CatalogMaintenance is a presentation workflow over those primitives, not a service dependency of other actions.
- Shared/Stock: available balance, reserve/release/consume, receive, issue and transfer primitives take the caller's current connection/transaction and independent stock keys. Domain policies remain in the owning title.
- Shared/Money: checked quantities/prices/rounding calculations return capability-specific immutable outcomes; reusable receiver helpers live in Shared/DevCode.cs rather than proliferating utility classes.
- Shared/Documents: render a supplied immutable document snapshot to a stream/file; no dependency on the InvoiceDocuments action service or its DTOs.
- Shared/PracticeData: fixture records and parser, owned once; only PracticeSetup may mutate a marked workspace to seed/reset it.

These are in-process contracts. Persisted exchange formats and import guarantees are separately specified in business-exchange.md.
