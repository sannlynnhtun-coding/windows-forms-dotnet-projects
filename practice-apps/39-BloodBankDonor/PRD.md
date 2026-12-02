# Blood Bank Donor & Inventory Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track blood donors, donation history, and blood unit inventory by blood group and expiry.

**In Scope:**
- Donor registration
- Donation recording
- Blood unit inventory (bag number, group, expiry)
- Issue to hospital/patient
- Expiry and stock alerts

**Out of Scope:**
- Cross-matching detailed
- Component separation tracking complex

## 2. Target Users

- Blood bank technicians
- Donor coordinators
- Administrators

## 3. Core End-User Workflows & Features

- Register donor with blood group.
- Record donation and create blood unit.
- Search available units by group.
- Issue unit (mark as issued).
- Alert for near-expiry units.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Donors (
    DonorId INTEGER PRIMARY KEY,
    Name TEXT,
    BloodGroup TEXT,
    Phone TEXT,
    LastDonationDate TEXT
);
CREATE TABLE BloodUnits (
    UnitId INTEGER PRIMARY KEY,
    BagNo TEXT UNIQUE,
    DonorId INTEGER,
    BloodGroup TEXT,
    CollectionDate TEXT,
    ExpiryDate TEXT,
    Status TEXT, -- Available, Issued, Expired, Discarded
    IssuedTo TEXT
);
```

## 5. WinForms UI Screens & Controls

- DonorRegistrationForm
- DonationEntryForm
- InventoryForm (filter by group and status, DataGridView)
- IssueForm
- ExpiryAlertForm
- ReportsForm

## 6. Acceptance Criteria

1. Donors registered with blood group.
2. Donation creates unique blood unit with expiry.
3. Inventory shows available units by group.
4. Issue changes status and records recipient.
5. Near-expiry units highlighted.
6. Donor history viewable.

---
*End of PRD – Blood Bank Donor & Inventory Tracker*