# Workflow UI and Service Contract

## Common execution boundary

A title is selected by its original number/title in category navigation. Only delivered routes open real workflows; planned entries disclose their status. A workflow keeps its entry screen, input preparation, confirmation, business processing, success/failure feedback and subsequent screens under one owner. Forms bind and navigate; they contain no SQL, transaction handling or business policy.

Inputs become named immutable <ActionName>Request records in the owning workflow's models. The owning action service method retains the agreed action identifier (no generic Execute or appended Async), returns existing Shared.Result<<ActionName>Response>, and accepts cancellation for I/O. Do not change existing signatures merely for naming consistency. Services call capabilities, not other action services. Use existing EnumRespType outcomes and helpers. Success shows result.Data and result.Message; expected validation/not-found/conflict failures show a correction and stop before side effects. Do not read failure data as success. Keep technical diagnostics in logs without tokens or personal records.

The main workflow calls each meaningful validation/rule/persistence task, stores and checks its Result, then returns failure or proceeds. Tasks report their assigned outcome and do not trigger the next stage. Unexpected exceptions and cancellation retain the governing boundary handling. Keep the UI responsive during long work; cancelling must not publish a false success or a partial transaction.

Database flow: form -> owning feature service -> application Shared database adapter -> shared TursoDb. Adapter supplies configuration and connections; owning feature controls SQL/transaction business boundaries. Dispose resources after the complete transaction. Never duplicate provider construction in a form/service or share a mutable database between applications.

New action folders and supporting Tasks follow current global rules. Maintain explicit registrations centrally in FeatureManager.AddFeatures; preserve existing registration order/lifetimes and inventoried names during consolidation. Validate inventory support before changing source layout.

## Confirmation, retry and artifact behavior

- Destructive reset requires a valid practice marker, contained path, explicit confirmation and retained backup; cancelling leaves original data intact.
- A write confirmation carries a stable operation ID and request fingerprint. Retrying identical committed input returns the original outcome; using that ID with changed input reports conflict.
- Invalid stock, capacity, expired batch, duplicate serial or stale revision changes nothing. Financial output shows units/currency, supplied rates, subtotal, charges, total and change/balance.
- File selection and overwrite confirmation live in the form; validation and output publication live in the workflow. Failures keep original files/data; output links appear only after successful creation.
- Label external fixture operations on the screen and in instructions. Barcode keyboard/manual entry is a hardware fixture; the dedicated reader must actually decode generated images.

## Title routing baseline

This map adopts current metadata identifiers. Planned names are design contracts to implement, not existing routes or proof of functionality. Every row inherits its exact title, fixture, core workflows and positive scenario from the normative capability matrix; add invalid/failure/restart cases under FR-006. Preserve current delivered route identities.

| ID | Planned host | Workflow owner | Entry action | Baseline status |
| --- | --- | --- | --- | --- |
| 1 | BusinessPracticeSystem | SupermarketCheckout | ShowSupermarketCheckout | In progress |
| 2 | BusinessPracticeSystem | PharmacyStock | ShowPharmacyStock | Planned |
| 3 | BusinessPracticeSystem | RestaurantOrders | ShowRestaurantOrders | Planned |
| 4 | BusinessPracticeSystem | CafeBilling | ShowCafeBilling | Planned |
| 5 | BusinessPracticeSystem | BakeryShop | ShowBakeryShop | Planned |
| 6 | BusinessPracticeSystem | ElectronicsStock | ShowElectronicsStock | Planned |
| 7 | BusinessPracticeSystem | WarehouseControl | ShowWarehouseControl | Planned |
| 8 | BusinessPracticeSystem | WholesaleDistribution | ShowWholesaleDistribution | Planned |
| 9 | BusinessPracticeSystem | GarmentSales | ShowGarmentSales | Planned |
| 10 | BusinessPracticeSystem | HardwareBilling | ShowHardwareBilling | In progress |
| 11 | BusinessPracticeSystem | MobileImei | ShowMobileImei | Planned |
| 12 | BusinessPracticeSystem | BookstoreSales | ShowBookstoreSales | In progress |
| 13 | BusinessPracticeSystem | JewelryBilling | ShowJewelryBilling | Planned |
| 14 | BusinessPracticeSystem | StationeryStock | ShowStationeryStock | In progress |
| 15 | BusinessPracticeSystem | SpareParts | ShowSpareParts | Planned |
| 16 | BusinessPracticeSystem | GroceryScanning | ShowGroceryScanning | Planned |
| 17 | BusinessPracticeSystem | OrderFulfillment | ShowOrderFulfillment | Planned |
| 18 | BusinessPracticeSystem | SupplierProcurement | ShowSupplierProcurement | Planned |
| 19 | BusinessPracticeSystem | InvoiceDocuments | ShowInvoiceDocuments | Planned |
| 20 | BusinessPracticeSystem | BranchExchange | ShowBranchExchange | Planned |
| 21 | EducationPracticeSystem | None | None | Planned |
| 22 | EducationPracticeSystem | None | None | Planned |
| 23 | EducationPracticeSystem | None | None | Planned |
| 24 | EducationPracticeSystem | None | None | Planned |
| 25 | EducationPracticeSystem | None | None | Planned |
| 26 | EducationPracticeSystem | None | None | Planned |
| 27 | EducationPracticeSystem | None | None | Planned |
| 28 | EducationPracticeSystem | None | None | Planned |
| 29 | EducationPracticeSystem | None | None | Planned |
| 30 | EducationPracticeSystem | None | None | Planned |
| 31 | EducationPracticeSystem | None | None | Planned |
| 32 | EducationPracticeSystem | None | None | Planned |
| 33 | EducationPracticeSystem | None | None | Planned |
| 34 | EducationPracticeSystem | None | None | Planned |
| 35 | EducationPracticeSystem | None | None | Planned |
| 36 | HealthcarePracticeSystem | None | None | Planned |
| 37 | HealthcarePracticeSystem | None | None | Planned |
| 38 | HealthcarePracticeSystem | None | None | Planned |
| 39 | HealthcarePracticeSystem | None | None | Planned |
| 40 | HealthcarePracticeSystem | None | None | Planned |
| 41 | HealthcarePracticeSystem | None | None | Planned |
| 42 | HealthcarePracticeSystem | None | None | Planned |
| 43 | HealthcarePracticeSystem | None | None | Planned |
| 44 | HealthcarePracticeSystem | None | None | Planned |
| 45 | HealthcarePracticeSystem | None | None | Planned |
| 46 | HospitalityPracticeSystem | None | None | Planned |
| 47 | HospitalityPracticeSystem | None | None | Planned |
| 48 | HospitalityPracticeSystem | None | None | Planned |
| 49 | HospitalityPracticeSystem | None | None | Planned |
| 50 | HospitalityPracticeSystem | None | None | Planned |
| 51 | HospitalityPracticeSystem | None | None | Planned |
| 52 | HospitalityPracticeSystem | None | None | Planned |
| 53 | HospitalityPracticeSystem | None | None | Planned |
| 54 | HospitalityPracticeSystem | None | None | Planned |
| 55 | HospitalityPracticeSystem | None | None | Planned |
| 56 | HospitalityPracticeSystem | None | None | Planned |
| 57 | HospitalityPracticeSystem | None | None | Planned |
| 58 | HospitalityPracticeSystem | None | None | Planned |
| 59 | HospitalityPracticeSystem | None | None | Planned |
| 60 | HospitalityPracticeSystem | None | None | Planned |
| 61 | OfficePracticeSystem | None | None | Planned |
| 62 | OfficePracticeSystem | None | None | Planned |
| 63 | OfficePracticeSystem | None | None | Planned |
| 64 | OfficePracticeSystem | None | None | Planned |
| 65 | OfficePracticeSystem | None | None | Planned |
| 66 | OfficePracticeSystem | None | None | Planned |
| 67 | OfficePracticeSystem | None | None | Planned |
| 68 | OfficePracticeSystem | None | None | Planned |
| 69 | OfficePracticeSystem | None | None | Planned |
| 70 | OfficePracticeSystem | None | None | Planned |
| 71 | OfficePracticeSystem | None | None | Planned |
| 72 | OfficePracticeSystem | None | None | Planned |
| 73 | OfficePracticeSystem | None | None | Planned |
| 74 | OfficePracticeSystem | None | None | Planned |
| 75 | OfficePracticeSystem | None | None | Planned |
| 76 | DesktopUtilitiesSystem | None | None | Planned |
| 77 | DesktopUtilitiesSystem | None | None | Planned |
| 78 | DesktopUtilitiesSystem | None | None | Planned |
| 79 | DesktopUtilitiesSystem | None | None | Planned |
| 80 | DesktopUtilitiesSystem | None | None | Planned |
| 81 | DesktopUtilitiesSystem | None | None | Planned |
| 82 | DesktopUtilitiesSystem | None | None | Planned |
| 83 | DesktopUtilitiesSystem | None | None | Planned |
| 84 | DesktopUtilitiesSystem | None | None | Planned |
| 85 | DesktopUtilitiesSystem | None | None | Planned |
| 86 | DesktopUtilitiesSystem | None | None | Planned |
| 87 | DesktopUtilitiesSystem | None | None | Planned |
| 88 | DesktopUtilitiesSystem | None | None | Planned |
| 89 | DesktopUtilitiesSystem | None | None | Planned |
| 90 | DesktopUtilitiesSystem | None | None | Planned |
| 91 | ArcadePracticeSystem | None | None | Planned |
| 92 | ArcadePracticeSystem | None | None | Planned |
| 93 | ArcadePracticeSystem | None | None | Planned |
| 94 | ArcadePracticeSystem | None | None | Planned |
| 95 | ArcadePracticeSystem | None | None | Planned |
| 96 | ArcadePracticeSystem | None | None | Planned |
| 97 | ArcadePracticeSystem | None | None | Planned |
| 98 | ArcadePracticeSystem | None | None | Planned |
| 99 | ArcadePracticeSystem | None | None | Planned |
| 100 | ArcadePracticeSystem | None | None | Planned |

## Required diagrams before complex implementation

For each complex workflow, add a concrete actor/use-case diagram and a flow diagram covering validation, conflict, confirmation, commit and failure outcomes to its title design/walkthrough before coding. The following flow is the shared decision model; it does not replace title-specific diagrams.

```mermaid
flowchart TD
    A[Open title workflow] --> B[Prepare input]
    B --> C{Input valid?}
    C -- No --> D[Show correction]
    D --> B
    C -- Yes --> E{Business rules pass?}
    E -- No --> F[Show reason without changes]
    E -- Yes --> G{Confirm when required}
    G -- Cancel --> B
    G -- Continue --> H[Commit operation and related data]
    H --> I{Committed?}
    I -- Yes --> J[Show saved outcome]
    I -- Failure --> K[Show safe failure and retry guidance]
```
