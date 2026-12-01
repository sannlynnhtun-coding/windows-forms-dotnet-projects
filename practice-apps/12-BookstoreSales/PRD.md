# Bookstore Management System – MVP Product Requirements Document

**Technology Stack**: `.NET 10 Windows Forms` + `Turso SQLite (libSQL)` | **Version**: `1.0 MVP`

## 1. Product Vision & Scope
- **Vision**: Manage book inventory by ISBN, authors, and process sales.
- **In Scope (MVP)**: Book catalog (ISBN, title, author, price, stock), billing, sales reports.

## 2. Target Users
Bookstore staff, Owners.

## 3. Core End-User Workflows & Features
1. Login & Dashboard.
2. Add books to catalog.
3. Sell books and deduct copy counts atomically.

## 4. Turso SQLite Database Tables
`PracticeItem`, `PracticeOperation`.

## 5. WinForms UI Screens & Controls (Split Forms)
- `LoginForm.cs`
- `DashboardForm.cs`
- `BookstoreSalesForm.cs`
- `BookCatalogForm.cs`

## 6. Acceptance Criteria
- Book sales reduce remaining copy counts atomically.
- `dotnet build` passes with 0 warnings and 0 errors.
