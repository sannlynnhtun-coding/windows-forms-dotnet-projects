# Automobile Spare Parts Management – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Inventory and billing for auto spare parts with part numbers and vehicle compatibility.
- **In Scope (MVP)**: Part catalog, compatibility search, billing, stock management.

## 2. Target Users
Parts counter staff, Shop owners.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Add parts with compatible vehicle models.
3. Bill parts and deduct stock atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `SparePartsForm.cs`
- `PartCatalogForm.cs`

## 6. Acceptance Criteria
- Parts tracked and billed atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
