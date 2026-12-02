# Multi-Branch Retail Sync Tool – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop tool for multi-branch retailers to sync product masters and view consolidated sales using Turso’s distributed SQLite capabilities.

**In Scope:**
- Central product master
- Branch-specific sales entry
- Manual or Turso-based sync of products
- Consolidated sales view
- Branch management

**Out of Scope:**
- Real-time conflict resolution advanced
- Full offline-first with automatic sync (basic for MVP)

## 2. Target Users

- Multi-store owners
- Branch managers
- Central admins

## 3. Core End-User Workflows & Features

- Admin maintains products.
- Branches download/sync product list (Turso).
- Branches enter daily sales (or full POS simplified).
- Central views total sales by branch.
- Stock optional per branch.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Branches (
    BranchId INTEGER PRIMARY KEY,
    BranchName TEXT,
    Location TEXT
);
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    Name TEXT,
    Price REAL,
    -- synced via Turso
);
CREATE TABLE BranchSales (
    SaleId INTEGER PRIMARY KEY,
    BranchId INTEGER,
    SaleDate TEXT,
    TotalAmount REAL,
    ItemCount INTEGER
);
CREATE TABLE BranchSaleItems (... optional);
```

Use Turso database for shared Products table; local or synced for sales.

## 5. WinForms UI Screens & Controls

- BranchManagementForm (admin)
- ProductSyncForm (button Sync from Turso)
- SalesEntryForm (per branch)
- ConsolidatedReportForm (branch filter, totals)
- Dashboard (total across branches)

## 6. Acceptance Criteria

1. Products can be synced across branches via Turso.
2. Branch sales recorded separately.
3. Central report shows per-branch and total sales.
4. New product at central appears after sync at branch.
5. Basic multi-branch visibility achieved.

---
*End of PRD – Multi-Branch Retail Sync Tool*