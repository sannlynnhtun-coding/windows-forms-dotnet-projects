# HR Leave & Shift Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage employee leave requests, approvals, balances, and basic shift assignments.

**In Scope:**
- Leave type master
- Leave application and approval
- Leave balance tracking
- Shift roster simple
- Reports

**Out of Scope:**
- Biometric integration
- Complex shift patterns

## 2. Target Users

- HR staff
- Managers (approvers)
- Employees (via HR)

## 3. Core End-User Workflows & Features

- Define leave types and entitlements.
- Submit leave request.
- Approve or reject.
- Update balance.
- Assign shifts.
- View leave calendar or list.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE LeaveTypes (
    LeaveTypeId INTEGER PRIMARY KEY,
    Name TEXT, AnnualEntitlement INTEGER
);
CREATE TABLE Employees (...);
CREATE TABLE LeaveBalances (
    BalanceId INTEGER PRIMARY KEY,
    EmpId INTEGER, LeaveTypeId INTEGER, Balance REAL
);
CREATE TABLE LeaveRequests (
    RequestId INTEGER PRIMARY KEY,
    EmpId INTEGER,
    LeaveTypeId INTEGER,
    FromDate TEXT, ToDate TEXT,
    Days REAL, Status TEXT, Remarks TEXT
);
CREATE TABLE Shifts (
    ShiftId INTEGER PRIMARY KEY,
    EmpId INTEGER, ShiftDate TEXT, ShiftName TEXT
);
```

## 5. WinForms UI Screens & Controls

- LeaveTypeForm
- LeaveRequestForm
- ApprovalForm (pending list)
- BalanceViewForm
- ShiftRosterForm
- Reports

## 6. Acceptance Criteria

1. Leave types and balances managed.
2. Requests submitted and status updated.
3. Approval deducts balance correctly.
4. Cannot apply if insufficient balance (warning).
5. Shift assignments saved.
6. Reports by employee and status accurate.

---
*End of PRD – HR Leave & Shift Management System*