# Bus Ticket Booking & Seat Selector – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Book bus tickets with visual seat selection for operators or agents.

**In Scope:**
- Bus and route master
- Trip schedule
- Visual seat map
- Booking with passenger details
- Ticket print

**Out of Scope:**
- Live GPS
- Online payment gateway

## 2. Target Users

- Bus operators
- Booking agents
- Counter staff

## 3. Core End-User Workflows & Features

- Define bus with seat layout.
- Create trip.
- Select available seats on map.
- Enter passenger and book.
- Print ticket.
- View booked seats.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Buses (
    BusId INTEGER PRIMARY KEY,
    BusNo TEXT, TotalSeats INTEGER, Layout TEXT -- simple description
);
CREATE TABLE Trips (
    TripId INTEGER PRIMARY KEY,
    BusId INTEGER,
    Route TEXT,
    DepartDate TEXT, DepartTime TEXT,
    Fare REAL
);
CREATE TABLE Seats (
    SeatId INTEGER PRIMARY KEY,
    TripId INTEGER,
    SeatNo TEXT,
    Status TEXT -- Available, Booked
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    TripId INTEGER,
    SeatId INTEGER,
    PassengerName TEXT, Phone TEXT,
    BookingDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- BusMasterForm
- TripForm
- SeatMapForm (Panel or buttons colored by status)
- BookingForm
- TicketPrintForm
- Reports

## 6. Acceptance Criteria

1. Trips created with seats.
2. Seat map shows available/booked.
3. Booking marks seat Booked.
4. Ticket generated with seat number.
5. Cannot book already booked seat.
6. Passenger list per trip available.

---
*End of PRD – Bus Ticket Booking & Seat Selector*