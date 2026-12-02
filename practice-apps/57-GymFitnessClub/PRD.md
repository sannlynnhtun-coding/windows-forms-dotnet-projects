# Gym & Fitness Club Membership Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage gym memberships, plans, renewals, and attendance check-in.

**In Scope:**
- Membership plans
- Member registration
- Renewal and payment
- Check-in (barcode or manual)
- Expiry alerts

**Out of Scope:**
- Workout tracking
- Trainer scheduling complex

## 2. Target Users

- Gym front desk
- Managers
- Owners

## 3. Core End-User Workflows & Features

- Define plans (monthly, quarterly, yearly).
- Register member and assign plan.
- Record payment and set expiry.
- Check-in member.
- Alert for expiring memberships.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Plans (
    PlanId INTEGER PRIMARY KEY,
    PlanName TEXT, DurationDays INTEGER, Price REAL
);
CREATE TABLE Members (
    MemberId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, JoinDate TEXT,
    PlanId INTEGER, ExpiryDate TEXT, Status TEXT,
    Barcode TEXT
);
CREATE TABLE Payments (
    PaymentId INTEGER PRIMARY KEY,
    MemberId INTEGER, Amount REAL, PaymentDate TEXT, PlanId INTEGER
);
CREATE TABLE CheckIns (
    CheckInId INTEGER PRIMARY KEY,
    MemberId INTEGER, CheckInTime TEXT
);
```

## 5. WinForms UI Screens & Controls

- PlanMasterForm
- MemberRegistrationForm
- RenewalForm
- CheckInForm (barcode focused)
- ExpiryAlertForm
- Reports

## 6. Acceptance Criteria

1. Plans and members managed.
2. Expiry date set on payment/renewal.
3. Check-in records attendance.
4. Expiring members listed.
5. Payment history available.
6. Status updates on expiry.

---
*End of PRD – Gym & Fitness Club Membership Manager*