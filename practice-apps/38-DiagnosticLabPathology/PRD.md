# Diagnostic Lab & Pathology Report System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage lab test orders, sample tracking, result entry, and report generation for diagnostic labs.

**In Scope:**
- Test master with normal ranges
- Patient order entry
- Result entry
- Report PDF generation
- Status tracking (Ordered → Sampled → Resulted → Reported)

**Out of Scope:**
- Analyzer machine integration
- Complex multi-parameter formulas

## 2. Target Users

- Lab reception
- Technicians
- Pathologists
- Lab managers

## 3. Core End-User Workflows & Features

- Create patient order with selected tests.
- Enter results against normal range.
- Flag abnormal values.
- Generate printable/PDF report.
- Track order status.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Tests (
    TestId INTEGER PRIMARY KEY,
    TestName TEXT,
    NormalRange TEXT,
    Unit TEXT,
    Price REAL
);
CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    OrderDate TEXT,
    Status TEXT
);
CREATE TABLE OrderTests (
    OTId INTEGER PRIMARY KEY,
    OrderId INTEGER,
    TestId INTEGER,
    ResultValue TEXT,
    IsAbnormal INTEGER,
    Remarks TEXT
);
```

## 5. WinForms UI Screens & Controls

- TestMasterForm
- OrderEntryForm (patient + multi-select tests)
- ResultEntryForm (grid with normal range display)
- ReportPreviewForm
- OrderStatusForm
- Dashboard

## 6. Acceptance Criteria

1. Tests defined with ranges.
2. Order created with multiple tests.
3. Results entered and abnormal flagged.
4. Report generated with patient details, results, and ranges.
5. Status updates through workflow.
6. Search by patient or order number.

---
*End of PRD – Diagnostic Lab & Pathology Report System*