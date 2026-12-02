# Resort & Spa Booking Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Handle room and spa/activity bookings for resorts with package options.

**In Scope:**
- Room and spa service catalog
- Booking creation
- Package bundling simple
- Guest check-in
- Billing

**Out of Scope:**
- Online booking engine
- Staff scheduling complex

## 2. Target Users

- Resort front office
- Spa reception
- Managers

## 3. Core End-User Workflows & Features

- Define rooms and spa treatments.
- Create booking (room + optional spa).
- Check-in guest.
- Add services during stay.
- Generate final bill.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Rooms (...);
CREATE TABLE SpaServices (
    ServiceId INTEGER PRIMARY KEY,
    Name TEXT, DurationMinutes INTEGER, Price REAL
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    GuestName TEXT, Phone TEXT,
    CheckIn TEXT, CheckOut TEXT,
    RoomId INTEGER,
    Total REAL, Status TEXT
);
CREATE TABLE BookingServices (
    BSId INTEGER PRIMARY KEY,
    BookingId INTEGER,
    ServiceId INTEGER,
    ServiceDate TEXT, Price REAL
);
```

## 5. WinForms UI Screens & Controls

- ServiceCatalogForm
- BookingForm
- CheckInForm
- AddServiceForm
- BillingForm
- CalendarViewForm (simple)

## 6. Acceptance Criteria

1. Rooms and services defined.
2. Bookings created with optional services.
3. Services addable during stay.
4. Final bill includes room + services.
5. Status tracked (Booked, CheckedIn, Completed).
6. No double room booking.

---
*End of PRD – Resort & Spa Booking Manager*