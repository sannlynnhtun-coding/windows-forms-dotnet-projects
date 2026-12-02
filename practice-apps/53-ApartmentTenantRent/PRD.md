# Apartment Tenant & Rent Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage apartment units, tenants, lease agreements, and monthly rent collection.

**In Scope:**
- Unit master
- Tenant registration and lease
- Monthly rent demand
- Payment recording
- Outstanding reports

**Out of Scope:**
- Maintenance requests complex
- Online payment

## 2. Target Users

- Property owners
- Building managers
- Accounts staff

## 3. Core End-User Workflows & Features

- Add units.
- Assign tenant with lease start/end and rent amount.
- Generate monthly rent dues.
- Record payments.
- View outstanding and tenant history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Units (
    UnitId INTEGER PRIMARY KEY,
    UnitNo TEXT, Floor TEXT, RentAmount REAL, Status TEXT
);
CREATE TABLE Tenants (
    TenantId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, IDProof TEXT
);
CREATE TABLE Leases (
    LeaseId INTEGER PRIMARY KEY,
    UnitId INTEGER,
    TenantId INTEGER,
    StartDate TEXT, EndDate TEXT,
    MonthlyRent REAL, Status TEXT
);
CREATE TABLE RentPayments (
    PaymentId INTEGER PRIMARY KEY,
    LeaseId INTEGER,
    MonthYear TEXT,
    AmountDue REAL,
    AmountPaid REAL,
    PaymentDate TEXT,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- UnitMasterForm
- TenantLeaseForm
- RentCollectionForm
- OutstandingReportForm
- TenantHistoryForm
- Dashboard

## 6. Acceptance Criteria

1. Units and tenants managed.
2. Lease links tenant to unit.
3. Monthly dues generated.
4. Payments reduce outstanding.
5. Outstanding report accurate.
6. Lease history maintained.

---
*End of PRD – Apartment Tenant & Rent Tracker*