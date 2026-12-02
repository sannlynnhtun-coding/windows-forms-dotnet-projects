# Scholarship & Financial Aid Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track scholarship applications, approvals, and disbursements for students.

**In Scope:**
- Scholarship scheme master
- Student application
- Approval workflow
- Disbursement recording
- Reports

**Out of Scope:**
- Auto eligibility calculation complex
- Bank integration

## 2. Target Users

- Scholarship cell staff
- Administrators
- Accounts

## 3. Core End-User Workflows & Features

- Define scholarship schemes (amount, criteria notes).
- Enter student application.
- Approve/reject with remarks.
- Record disbursement.
- View student scholarship history and pending.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Schemes (
    SchemeId INTEGER PRIMARY KEY,
    SchemeName TEXT,
    Amount REAL,
    Description TEXT
);
CREATE TABLE Applications (
    AppId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    SchemeId INTEGER,
    AppliedDate TEXT,
    Status TEXT, -- Applied, Approved, Rejected, Disbursed
    Remarks TEXT
);
CREATE TABLE Disbursements (
    DisbId INTEGER PRIMARY KEY,
    AppId INTEGER,
    Amount REAL,
    DisbDate TEXT,
    Mode TEXT
);
```

## 5. WinForms UI Screens & Controls

- SchemeMasterForm
- ApplicationEntryForm
- ApprovalForm (list of pending)
- DisbursementForm
- StudentScholarshipHistoryForm
- ReportsForm

## 6. Acceptance Criteria

1. Schemes created.
2. Applications submitted and status updated.
3. Disbursement recorded against approved application.
4. History viewable per student.
5. Reports by scheme and status accurate.
6. Cannot disburse unapproved application.

---
*End of PRD – Scholarship & Financial Aid Tracker*