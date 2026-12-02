# Parking Lot Slot & Fee Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage parking slots, vehicle entry/exit, and fee calculation for parking lots.

**In Scope:**
- Slot master
- Vehicle entry with time
- Exit and fee calculation
- Receipt
- Occupancy view

**Out of Scope:**
- ANPR camera integration
- Monthly pass complex billing

## 2. Target Users

- Parking attendants
- Lot managers
- Owners

## 3. Core End-User Workflows & Features

- Define slots.
- Record vehicle entry (number, time, slot).
- On exit calculate fee based on duration.
- Generate receipt.
- View available slots.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Slots (
    SlotId INTEGER PRIMARY KEY,
    SlotNo TEXT UNIQUE,
    Status TEXT -- Available, Occupied
);
CREATE TABLE ParkingEntries (
    EntryId INTEGER PRIMARY KEY,
    SlotId INTEGER,
    VehicleNo TEXT,
    EntryTime TEXT,
    ExitTime TEXT,
    DurationMinutes INTEGER,
    FeeAmount REAL,
    Status TEXT -- Parked, Exited
);
CREATE TABLE FeeRates (
    RateId INTEGER PRIMARY KEY,
    VehicleType TEXT,
    RatePerHour REAL
);
```

## 5. WinForms UI Screens & Controls

- SlotMasterForm
- EntryForm (vehicle no, slot assign)
- ExitForm (fee calculation Label)
- ReceiptForm
- OccupancyDashboard
- Reports

## 6. Acceptance Criteria

1. Slots tracked as available/occupied.
2. Entry assigns slot.
3. Exit calculates fee correctly by duration.
4. Receipt generated.
5. Slot freed on exit.
6. Occupancy view accurate.

---
*End of PRD – Parking Lot Slot & Fee Management*