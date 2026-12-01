# Preservation Baseline: 14 WinForms Applications

**Captured**: 2026-12-02 | **Source Revision**: `9ccd0aa` | **Authoritative Source**: `architecture/workflow-ownership.json`

## Preserved Applications & Ownership Counts

| Application | Project Path | Actions | Forms | Screen Registrations |
|-------------|--------------|---------|-------|----------------------|
| `PayrollSystem` | `PayrollSystem/PayrollSystem/PayrollSystem.csproj` | 19 | 6 | 0 |
| `InventorySystem` | `InventorySystem/InventorySystem/InventorySystem.csproj` | 35 | 10 | 1 |
| `EnrollmentSystem` | `EnrollmentSystem/EnrollmentSystem/EnrollmentSystem.csproj` | 40 | 16 | 3 |
| `SchoolLibrarySystem` | `SchoolLibrarySystem/SchoolLibrarySystem/SchoolLibrarySystem.csproj` | 38 | 11 | 1 |
| `BakeryInventorySystem` | `BakeryInventorySystem/BakeryInventorySystem/BakeryInventorySystem.csproj` | 27 | 12 | 0 |
| `LeaveManagementSystem` | `LeaveManagementSystem/LeaveManagementSystem/LeaveManagementSystem.csproj` | 32 | 10 | 1 |
| `HumanResourceManagementSystem` | `HumanResourceManagementSystem/HumanResourceManagementSystem/HumanResourceManagementSystem.csproj` | 51 | 12 | 0 |
| `RealEstateManagementSystem` | `RealEstateManagementSystem/RealEstateManagementSystem/RealEstateManagementSystem.csproj` | 86 | 31 | 0 |
| `PizzaOrderingSystem` | `PizzaOrderingSystem/PizzaOrderingSystem/PizzaOrderingSystem.csproj` | 3 | 1 | 0 |
| `LibraryManagementSystem` | `LibraryManagementSystem/LibraryManagementSystem/LibraryManagementSystem.csproj` | 38 | 12 | 2 |
| `BillingSystem` | `BillingSystem/BillingSystem/BillingSystem.csproj` | 2 | 1 | 0 |
| `MemberManagementSystem` | `MemberManagementSystem/MemberManagementSystem/MemberManagementSystem.csproj` | 5 | 1 | 0 |
| `CafePointOfSaleSystem` | `CafePointOfSaleSystem/CafePointOfSaleSystem/CafePointOfSaleSystem.csproj` | 11 | 5 | 1 |
| `BusinessPracticeSystem` | `BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj` | 24 | 8 | 8 |

## Preservation Guarantees

- **Public signatures, form/resource/report identities, database schemas/configuration, and registration order/lifetimes**: Recorded in `architecture/workflow-ownership.json` and preserved across all 13 original applications and `BusinessPracticeSystem` unless explicitly authorized.
- **Database Boundary**: All 14 applications reference `shared/TursoDatabase/TursoDatabase.csproj` and pass `python tooling/audit_turso.py` with 0 common Turso violations.
