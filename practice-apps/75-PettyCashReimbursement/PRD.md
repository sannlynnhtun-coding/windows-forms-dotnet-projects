# Petty Cash & Reimbursement Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track petty cash expenses and employee reimbursement claims.

**In Scope:**
- Petty cash fund
- Expense vouchers
- Reimbursement requests
- Approval basic
- Balance reports

**Out of Scope:**
- Full accounting integration
- Receipt OCR

## 2. Target Users

- Cashiers
- Employees
- Finance approvers

## 3. Core End-User Workflows & Features

- Maintain petty cash balance.
- Record petty cash expenses.
- Submit reimbursement claim.
- Approve and pay.
- View balances and history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE PettyCash (
    TransId INTEGER PRIMARY KEY,
    TransDate TEXT,
    Type TEXT, -- Receipt, Expense
    Amount REAL,
    Description TEXT,
    BalanceAfter REAL
);
CREATE TABLE Reimbursements (
    ClaimId INTEGER PRIMARY KEY,
    EmployeeName TEXT,
    ClaimDate TEXT,
    Amount REAL,
    Description TEXT,
    Status TEXT, -- Pending, Approved, Paid
    PaidDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- PettyCashEntryForm
- ReimbursementClaimForm
- ApprovalForm
- BalanceReportForm
- Dashboard

## 6. Acceptance Criteria

1. Petty cash transactions update balance.
2. Claims submitted with status.
3. Approval and payment recorded.
4. Balance always accurate.
5. History reports available.
6. Cannot go negative without warning.

---
*End of PRD – Petty Cash & Reimbursement Tracker*