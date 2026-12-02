# Health Insurance Claim Processor – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Record and track health insurance claims from submission to settlement for clinics or hospitals.

**In Scope:**
- Patient and policy details
- Claim creation with bill amount
- Status workflow (Submitted → Approved → Settled / Rejected)
- Document checklist
- Reports

**Out of Scope:**
- Direct insurer API
- Complex adjudication rules

## 2. Target Users

- Insurance desk staff
- Billing team
- Administrators

## 3. Core End-User Workflows & Features

- Register patient insurance policy.
- Create claim against treatment/bill.
- Update claim status with remarks.
- Track pending and settled claims.
- Generate claim summary reports.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Policies (
    PolicyId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    InsurerName TEXT,
    PolicyNo TEXT,
    ValidTill TEXT
);
CREATE TABLE Claims (
    ClaimId INTEGER PRIMARY KEY,
    PolicyId INTEGER,
    ClaimDate TEXT,
    ClaimAmount REAL,
    ApprovedAmount REAL,
    Status TEXT,
    Remarks TEXT
);
CREATE TABLE ClaimDocuments (
    DocId INTEGER PRIMARY KEY,
    ClaimId INTEGER,
    DocName TEXT,
    IsSubmitted INTEGER
);
```

## 5. WinForms UI Screens & Controls

- PolicyForm
- ClaimEntryForm
- ClaimStatusUpdateForm
- PendingClaimsForm (DataGridView filter)
- ReportsForm
- Dashboard

## 6. Acceptance Criteria

1. Policies recorded for patients.
2. Claims created with amount.
3. Status updated through workflow.
4. Approved vs claimed amount tracked.
5. Document checklist maintained.
6. Reports by status and insurer accurate.

---
*End of PRD – Health Insurance Claim Processor*