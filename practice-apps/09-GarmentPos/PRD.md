# Garment & Apparel Shop POS – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** POS for clothing stores handling sizes, colors, and variants with quick billing.

**In Scope:**
- Product with variants (size, color)
- Stock by variant
- Billing with variant selection
- Returns basic
- Sales reports

**Out of Scope:**
- Fashion season planning
- Online store sync

## 2. Target Users

- Sales staff
- Store managers

## 3. Core End-User Workflows & Features

- Add style → add size/color variants with stock.
- Billing: search style → select size/color → add.
- Simple return (restock).

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Styles (
    StyleId INTEGER PRIMARY KEY,
    Name TEXT,
    Category TEXT, -- Shirt, Pant
    BasePrice REAL
);
CREATE TABLE Variants (
    VariantId INTEGER PRIMARY KEY,
    StyleId INTEGER,
    Size TEXT,
    Color TEXT,
    SKU TEXT,
    StockQty INTEGER,
    Price REAL
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (
    ..., VariantId INTEGER, Qty INTEGER
);
```

## 5. WinForms UI Screens & Controls

- StyleManagementForm
- VariantStockForm (grid)
- BillingForm (style search, size/color ComboBoxes or buttons)
- Reports

## 6. Acceptance Criteria

1. Variants tracked separately.
2. Sale reduces correct variant stock.
3. Billing easy for staff.
4. Return increases stock.
5. Reports by style/size.

---
*End of PRD – Garment & Apparel Shop POS*