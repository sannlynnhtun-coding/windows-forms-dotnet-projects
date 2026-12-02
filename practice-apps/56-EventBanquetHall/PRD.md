# Event & Banquet Hall Reservation System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Reserve banquet halls or event spaces with date availability and basic billing.

**In Scope:**
- Hall / venue master
- Reservation booking
- Availability calendar
- Package or extra charges
- Invoice

**Out of Scope:**
- Catering menu detailed
- Staff allocation

## 2. Target Users

- Banquet managers
- Sales staff
- Owners

## 3. Core End-User Workflows & Features

- Define halls with capacity and rates.
- Check availability for dates.
- Create reservation.
- Add extras.
- Generate invoice.
- View calendar.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Halls (
    HallId INTEGER PRIMARY KEY,
    HallName TEXT, Capacity INTEGER, BaseRate REAL
);
CREATE TABLE Reservations (
    ResId INTEGER PRIMARY KEY,
    HallId INTEGER,
    CustomerName TEXT, Phone TEXT,
    EventDate TEXT, EventType TEXT,
    StartTime TEXT, EndTime TEXT,
    TotalAmount REAL, Status TEXT
);
CREATE TABLE Extras (
    ExtraId INTEGER PRIMARY KEY,
    ResId INTEGER,
    Description TEXT, Amount REAL
);
```

## 5. WinForms UI Screens & Controls

- HallMasterForm
- AvailabilityCalendarForm
- ReservationForm
- InvoiceForm
- Reports

## 6. Acceptance Criteria

1. Halls defined.
2. Reservations prevent double booking on same date.
3. Extras addable.
4. Invoice generated.
5. Calendar shows booked dates.
6. Status tracked.

---
*End of PRD – Event & Banquet Hall Reservation System*