# Hotel Room Reservation & Billing System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage hotel room inventory, reservations, check-in/check-out, and billing for small to medium hotels.

**In Scope:**
- Room master (type, rate, status)
- Reservation booking
- Check-in and check-out
- Folio / billing (room + extras)
- Occupancy reports

**Out of Scope:**
- Channel manager / OTA sync
- Housekeeping detailed module

## 2. Target Users

- Front desk staff
- Reservation agents
- Hotel managers

## 3. Core End-User Workflows & Features

- Define rooms and rates.
- Create reservation for dates.
- Check-in guest and assign room.
- Add extra charges.
- Check-out and generate bill.
- View availability calendar.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Rooms (
    RoomId INTEGER PRIMARY KEY,
    RoomNo TEXT UNIQUE,
    RoomType TEXT,
    RatePerNight REAL,
    Status TEXT -- Available, Occupied, Reserved, Maintenance
);
CREATE TABLE Guests (
    GuestId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, IDProof TEXT
);
CREATE TABLE Reservations (
    ResId INTEGER PRIMARY KEY,
    GuestId INTEGER,
    RoomId INTEGER,
    CheckInDate TEXT,
    CheckOutDate TEXT,
    Status TEXT
);
CREATE TABLE FolioItems (
    ItemId INTEGER PRIMARY KEY,
    ResId INTEGER,
    Description TEXT,
    Amount REAL,
    ItemDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- RoomMasterForm
- ReservationForm (date pickers, available rooms)
- CheckInForm
- FolioForm (add charges)
- CheckOutBillForm
- OccupancyDashboard
- Reports

## 6. Acceptance Criteria

1. Rooms managed with status.
2. Reservation prevents double booking for same dates.
3. Check-in changes status to Occupied.
4. Extra charges added to folio.
5. Check-out generates total bill and frees room.
6. Availability accurate.

---
*End of PRD – Hotel Room Reservation & Billing System*