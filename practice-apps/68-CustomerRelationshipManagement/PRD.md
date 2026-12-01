# MVP Product Requirements Document (PRD): 68 — Customer Relationship Management (CRM)

**Project**: `68-CustomerRelationshipManagement` | **Milestone**: `M5` | **Target**: End-User Ready Desktop MVP (`net10.0-windows` + Turso SQLite)

## 1. Product Vision & End-User Scope
Deliver a standalone, end-user ready Windows Forms desktop application for **Customer Relationship Management (CRM)** backed by local Turso SQLite persistence (`shared/TursoDatabase`). An end user can launch the application immediately with seeded sample data, search/filter records, add new records, execute the primary domain action with atomic validation, and review committed activity logs.

## 2. Target Users
- **Primary Operator**: Manages daily records, inventory/units, and executes transactions.
- **Reviewer / Auditor**: Inspects committed operation logs and balances.

## 3. Core End-User Workflows (MVP)
1. **Browse & Filter Records**: Load all records from Turso SQLite on startup; filter live by ID or name.
2. **Add New Record**: Create a new domain record (Name, Value/Price in minor units, Initial Units/Quantity) with input validation.
3. **Execute Primary Action**: Select a record, specify units/quantity, validate availability, commit the operation + unit deduction atomically in a Turso transaction, and display the receipt/log ID.
4. **View Activity Log**: Inspect committed operations with timestamps and totals.

## 4. Technical & Architectural Requirements
- **UI**: Modern `Segoe UI` WinForms layout (Slate-900 header, `DataGridView` with live search, Add Record & Execute Action panel, Emerald/Rose status feedback).
- **Architecture**: `FeatureManager.AddFeatures`, `GlobalUsings.cs`, `Shared/Result.cs`, `Shared/DevCode.cs`, action-folder/`Tasks/` services.
- **Database**: `TursoDb.BuildConnectionString` + `TursoDb.CreateConnection` with parameterized SQL and atomic transactions.
- **Quality Gate**: `dotnet build` with 0 warnings and 0 errors.
