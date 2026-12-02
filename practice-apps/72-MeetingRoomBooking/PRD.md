# Meeting Room Booking Scheduler – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Book meeting rooms with time slots and avoid conflicts for offices.

**In Scope:**
- Room master
- Booking with date/time
- Conflict detection
- Calendar view simple
- Cancellation

**Out of Scope:**
- Resource equipment booking
- Outlook integration

## 2. Target Users

- Office staff
- Receptionists
- Administrators

## 3. Core End-User Workflows & Features

- Define meeting rooms.
- Book room for date and time range.
- Check conflicts.
- View daily/weekly bookings.
- Cancel booking.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Rooms (
    RoomId INTEGER PRIMARY KEY,
    RoomName TEXT, Capacity INTEGER, Location TEXT
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    RoomId INTEGER,
    BookedBy TEXT,
    BookingDate TEXT,
    StartTime TEXT, EndTime TEXT,
    Purpose TEXT,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- RoomMasterForm
- BookingForm (date, time pickers, room ComboBox)
- CalendarViewForm
- ConflictAlert
- MyBookingsForm

## 6. Acceptance Criteria

1. Rooms defined.
2. Booking prevented on conflict.
3. Time slots validated (end > start).
4. Calendar shows bookings.
5. Cancellation updates status.
6. Reports by room available.

---
*End of PRD – Meeting Room Booking Scheduler*