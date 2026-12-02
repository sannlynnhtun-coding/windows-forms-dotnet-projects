# College Fee Collection Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage fee structures, generate fee demands, collect payments, and track outstanding fees for colleges or schools.

**In Scope:**
- Fee head master (tuition, exam, hostel etc.)
- Fee structure by program/year
- Demand generation
- Receipt generation on payment
- Outstanding reports

**Out of Scope:**
- Online payment gateway
- Scholarship auto-adjustment (manual)

## 2. Target Users

- Accounts / Fee counter staff
- Administrators

## 3. Core End-User Workflows & Features

- Define fee heads and structures.
- Generate fee demand for student or batch.
- Accept payment (cash/cheque/online manual) and issue receipt.
- View student ledger and outstanding.
- Daily collection report.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE FeeHeads (FeeHeadId INTEGER PRIMARY KEY, HeadName TEXT);
CREATE TABLE FeeStructures (
    StructureId INTEGER PRIMARY KEY,
    Program TEXT, Year TEXT, FeeHeadId INTEGER, Amount REAL
);
CREATE TABLE FeeDemands (
    DemandId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    FeeHeadId INTEGER,
    Amount REAL,
    DueDate TEXT,
    Status TEXT -- Pending, Partial, Paid
);
CREATE TABLE Payments (
    PaymentId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    DemandId INTEGER,
    AmountPaid REAL,
    PaymentDate TEXT,
    ReceiptNo TEXT UNIQUE,
    Mode TEXT
);
```

## 5. WinForms UI Screens & Controls

- FeeStructureForm
- DemandGenerationForm
- FeeCollectionForm (student search, outstanding grid, payment entry, receipt print)
- StudentLedgerForm
- CollectionReportForm
- OutstandingReportForm

## 6. Acceptance Criteria

1. Fee structure defined and applied to students.
2. Demands generated correctly.
3. Payment reduces outstanding and generates unique receipt number.
4. Partial payments supported.
5. Outstanding and daily collection reports accurate.
6. Receipt printable with student and fee details.

---
*End of PRD – College Fee Collection Management*