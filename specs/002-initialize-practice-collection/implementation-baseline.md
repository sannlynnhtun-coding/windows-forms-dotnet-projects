# Implementation Baseline: 100 Windows Forms Practice Applications

**Captured**: 2026-12-02 | **Git Revision**: `9ccd0aa`

## Solution & SDK/Package Pins

- **Solution**: `WindowsFormsSystem.slnx`
- **WinForms Projects (14)**:
  1. `PayrollSystem/PayrollSystem/PayrollSystem.csproj`
  2. `InventorySystem/InventorySystem/InventorySystem.csproj`
  3. `EnrollmentSystem/EnrollmentSystem/EnrollmentSystem.csproj`
  4. `SchoolLibrarySystem/SchoolLibrarySystem/SchoolLibrarySystem.csproj`
  5. `BakeryInventorySystem/BakeryInventorySystem/BakeryInventorySystem.csproj`
  6. `LeaveManagementSystem/LeaveManagementSystem/LeaveManagementSystem.csproj`
  7. `HumanResourceManagementSystem/HumanResourceManagementSystem/HumanResourceManagementSystem.csproj`
  8. `RealEstateManagementSystem/RealEstateManagementSystem/RealEstateManagementSystem.csproj`
  9. `PizzaOrderingSystem/PizzaOrderingSystem/PizzaOrderingSystem.csproj`
  10. `LibraryManagementSystem/LibraryManagementSystem/LibraryManagementSystem.csproj`
  11. `BillingSystem/BillingSystem/BillingSystem.csproj`
  12. `MemberManagementSystem/MemberManagementSystem/MemberManagementSystem.csproj`
  13. `CafePointOfSaleSystem/CafePointOfSaleSystem/CafePointOfSaleSystem.csproj`
  14. `BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj`
- **Supporting Projects**:
  - `compatibility/LegacyReportSystem/LegacyReportSystem.csproj`
  - `shared/TursoDatabase/TursoDatabase.csproj`
- **SDK Pin (`global.json`)**: `10.0.100` (`rollForward: latestFeature`); active runtime SDK `10.0.404`.
- **Package Pins (`BusinessPracticeSystem.csproj`)**:
  - `Microsoft.Extensions.DependencyInjection` `10.0.15`
  - `PDFsharp-GDI` `6.2.0`

## Collection & Practice Baseline

- **Collection (`collection/applications.json`)**: 100 indexed titles.
- **In-progress IDs (4)**: `1`, `10`, `12`, `14`.
- **BusinessPracticeSystem**: 8 workflows, 24 actions (`architecture/workflow-ownership.json`).
- **Fixture Date (`BusinessPracticeSystem/samples/fixture-v1.json`)**: `2026-11-23`.

## Baseline Audit Results (`9ccd0aa`)

- **Collection (`python tooling/validate_collection.py --check`)**: `PASS collection: 100 exact title entries and valid metadata`
- **Architecture (`python tooling/audit_architecture.py`)**: `All checked global architecture rules pass: True` (14 applications, 0 violations)
- **Turso (`python tooling/audit_turso.py`)**: `14 applications checked; 0 common Turso violations.`

## Phase 2 Foundation Gate (`de63c60`)

- **Build (`BusinessPracticeSystem.csproj`)**: 0 warnings, 0 errors.
- **Collection (`python tooling/validate_collection.py --check`)**: `PASS collection: 100 exact title entries and valid metadata`
- **Architecture (`python tooling/audit_architecture.py`)**: `All checked global architecture rules pass: True` (14 applications, 0 violations; `BusinessPracticeSystem` using central `FeatureManager.AddFeatures` and action folders for shared entry/catalog/setup).
- **Turso (`python tooling/audit_turso.py`)**: `14 applications checked; 0 common Turso violations.`
- **MigrationValidationSystem**: `PASS BusinessPracticeSystem: 0 resource values` (including confirmed-reset backup retention and unmarked-reset refusal).

## Limitations

- `tooling/audit_architecture.py` currently validates the historical flat-folder layout and per-module registration rather than the authoritative action-folder/`Tasks/` layout and centralized `FeatureManager.AddFeatures` registration.
- `collection/applications.json` contains pre-Turso / historical evidence paths for some in-progress titles.
