# Warehouse Stock Control System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Control warehouse stock with locations (aisle/rack), inbound/outbound, and basic cycle counting.

**In Scope:**
- Product master
- Location management
- Goods receipt (inbound)
- Issue / dispatch (outbound)
- Stock transfer between locations
- Stock reports by location

**Out of Scope:**
- Barcode scanning hardware integration (manual entry)
- Advanced WMS (picking waves)

## 2. Target Users

- Warehouse managers
- Storekeepers
- Dispatch staff

## 3. Core End-User Workflows & Features

- Receive goods against simple PO or direct.
- Put-away to location.
- Issue stock for sales/orders.
- Transfer stock.
- Stock take adjustment.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Locations (
    LocationId INTEGER PRIMARY KEY,
    Code TEXT UNIQUE, -- A1-01
    Description TEXT
);
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    SKU TEXT UNIQUE,
    Name TEXT,
    Unit TEXT
);
CREATE TABLE Stock (
    StockId INTEGER PRIMARY KEY,
    ProductId INTEGER,
    LocationId INTEGER,
    Qty REAL,
    UNIQUE(ProductId, LocationId)
);
CREATE TABLE Transactions (
    TransId INTEGER PRIMARY KEY,
    ProductId INTEGER,
    FromLocationId INTEGER,
    ToLocationId INTEGER,
    Qty REAL,
    TransType TEXT, -- Receipt, Issue, Transfer, Adjust
    TransDate TEXT,
    Reference TEXT,
    UserId INTEGER
);
```

## 5. WinForms UI Screens & Controls

- Dashboard (total SKUs, low stock)
- LocationForm
- ProductForm
- GoodsReceiptForm (product, location, qty)
- IssueForm
- TransferForm
- StockReportForm (filter by location/product)
- TransactionHistory

## 6. Acceptance Criteria

1. Stock increases on receipt to correct location.
2. Issue decreases stock; cannot go negative.
3. Transfer moves qty between locations.
4. Reports show accurate stock by location.
5. Transaction history complete.

---
*End of PRD – Warehouse Stock Control*