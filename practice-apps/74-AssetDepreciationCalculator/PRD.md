# Asset Depreciation Calculator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Calculate and track fixed asset depreciation using straight-line or declining balance methods.

**In Scope:**
- Asset master
- Depreciation method selection
- Schedule generation
- Book value tracking
- Reports

**Out of Scope:**
- Tax-specific rules complex
- Disposal accounting full

## 2. Target Users

- Accountants
- Finance staff
- Business owners

## 3. Core End-User Workflows & Features

- Add asset with cost, useful life, salvage.
- Choose method.
- Generate yearly depreciation schedule.
- View current book value.
- Reports.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Assets (
    AssetId INTEGER PRIMARY KEY,
    AssetName TEXT,
    PurchaseDate TEXT,
    Cost REAL,
    SalvageValue REAL,
    UsefulLifeYears INTEGER,
    Method TEXT, -- StraightLine, DecliningBalance
    CurrentBookValue REAL
);
CREATE TABLE DepreciationSchedule (
    SchedId INTEGER PRIMARY KEY,
    AssetId INTEGER,
    YearNo INTEGER,
    DepreciationAmount REAL,
    BookValue REAL
);
```

## 5. WinForms UI Screens & Controls

- AssetMasterForm
- DepreciationCalcForm
- ScheduleGridForm
- BookValueReport
- Dashboard

## 6. Acceptance Criteria

1. Assets added with parameters.
2. Straight-line depreciation correct.
3. Schedule generated for full life.
4. Book value updates.
5. Reports accurate.
6. Multiple assets supported.

---
*End of PRD – Asset Depreciation Calculator*