# Airline Ticket Reservation Desktop App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop tool for travel agents to manage flight inventory (manual) and issue tickets.

**In Scope:**
- Flight master (route, date, seats, fare)
- Passenger booking
- Seat selection basic
- Ticket generation
- Payment recording

**Out of Scope:**
- GDS / live airline API
- E-ticket regulatory full

## 2. Target Users

- Travel agents
- Ticketing staff

## 3. Core End-User Workflows & Features

- Add flights with available seats.
- Search flights by route and date.
- Book passenger and assign seat.
- Generate ticket.
- Record payment.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Flights (
    FlightId INTEGER PRIMARY KEY,
    FlightNo TEXT,
    FromCity TEXT, ToCity TEXT,
    DepartDate TEXT, DepartTime TEXT,
    TotalSeats INTEGER, AvailableSeats INTEGER,
    Fare REAL
);
CREATE TABLE Passengers (
    PassengerId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, IDNo TEXT
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    FlightId INTEGER,
    PassengerId INTEGER,
    SeatNo TEXT,
    BookingDate TEXT,
    Status TEXT,
    PNR TEXT UNIQUE
);
```

## 5. WinForms UI Screens & Controls

- FlightMasterForm
- FlightSearchForm
- BookingForm (passenger details + seat)
- TicketPreviewForm
- Reports

## 6. Acceptance Criteria

1. Flights added with seat count.
2. Booking reduces available seats.
3. Unique PNR generated.
4. Ticket printable.
5. Cannot book more than available seats.
6. Search by route/date works.

---
*End of PRD – Airline Ticket Reservation Desktop App*