# Automobile Spare Parts Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Inventory and billing for auto spare parts with part numbers, vehicle compatibility.

**In Scope:**
- Part master (part no, vehicle models, brand)
- Stock
- Billing
- Search by vehicle or part no
- Reports

**Out of Scope:**
- Vehicle service history

## 2. Target Users

- Parts counter staff
- Shop owners

## 3. Core End-User Workflows & Features

- Add parts with compatible vehicles.
- Search by car model or part number.
- Bill parts.
- Stock management.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Vehicles (
    VehicleId INTEGER PRIMARY KEY,
    Make TEXT, Model TEXT, Year TEXT
);
CREATE TABLE Parts (
    PartId INTEGER PRIMARY KEY,
    PartNo TEXT UNIQUE,
    Name TEXT,
    Brand TEXT,
    Price REAL,
    StockQty INTEGER
);
CREATE TABLE PartCompatibility (
    PartId INTEGER,
    VehicleId INTEGER
);
CREATE TABLE Sales (...);
CREATE TABLE SaleItems (...);
```

## 5. WinForms UI Screens & Controls

- PartForm (with multi-select vehicles)
- SearchForm (vehicle ComboBox filter)
- BillingForm
- Reports

## 6. Acceptance Criteria

1. Parts linked to vehicles.
2. Search by vehicle shows compatible parts.
3. Billing works.
4. Stock accurate.
5. Part number unique.

---
*End of PRD – Automobile Spare Parts*