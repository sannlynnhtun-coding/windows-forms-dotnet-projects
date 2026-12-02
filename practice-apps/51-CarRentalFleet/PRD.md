# Car Rental & Fleet Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage rental car fleet, bookings, and basic maintenance reminders.

**In Scope:**
- Vehicle master
- Customer booking
- Check-out / check-in with condition notes
- Billing (daily rate)
- Availability

**Out of Scope:**
- GPS tracking
- Insurance claims complex

## 2. Target Users

- Rental agency staff
- Fleet managers
- Owners

## 3. Core End-User Workflows & Features

- Add vehicles with daily rate.
- Book vehicle for dates.
- Check-out with odometer and notes.
- Check-in and calculate charges.
- View available fleet.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Vehicles (
    VehicleId INTEGER PRIMARY KEY,
    RegNo TEXT UNIQUE,
    Model TEXT, Type TEXT,
    DailyRate REAL,
    Status TEXT -- Available, Rented, Maintenance
);
CREATE TABLE Rentals (
    RentalId INTEGER PRIMARY KEY,
    VehicleId INTEGER,
    CustomerName TEXT, Phone TEXT,
    StartDate TEXT, EndDate TEXT,
    StartOdometer INTEGER,
    EndOdometer INTEGER,
    TotalCharge REAL,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- VehicleMasterForm
- BookingForm
- CheckOutForm
- CheckInForm (charge calculation)
- AvailabilityForm
- Reports

## 6. Acceptance Criteria

1. Vehicles added and status tracked.
2. Booking prevents overlap.
3. Check-out and check-in recorded with odometer.
4. Charges calculated based on days.
5. Availability accurate.
6. Rental history maintained.

---
*End of PRD – Car Rental & Fleet Management System*