# Cinema Ticket & Seat Booking App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Book cinema tickets with seat selection for movie shows.

**In Scope:**
- Movie and show master
- Screen seat layout
- Seat booking
- Ticket generation
- Show occupancy

**Out of Scope:**
- Online booking portal
- Food ordering

## 2. Target Users

- Cinema counter staff
- Booking agents
- Managers

## 3. Core End-User Workflows & Features

- Add movies and shows.
- Define seat layout.
- Select seats for a show.
- Book and print tickets.
- View available seats.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Movies (
    MovieId INTEGER PRIMARY KEY,
    Title TEXT, Duration INTEGER, Language TEXT
);
CREATE TABLE Shows (
    ShowId INTEGER PRIMARY KEY,
    MovieId INTEGER,
    ShowDate TEXT, ShowTime TEXT,
    ScreenNo TEXT, Price REAL
);
CREATE TABLE Seats (
    SeatId INTEGER PRIMARY KEY,
    ShowId INTEGER,
    SeatNo TEXT, RowName TEXT,
    Status TEXT -- Available, Booked
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    ShowId INTEGER,
    SeatId INTEGER,
    CustomerName TEXT,
    BookingTime TEXT
);
```

## 5. WinForms UI Screens & Controls

- MovieShowForm
- SeatMapForm (button grid colored)
- BookingForm
- TicketPrintForm
- Reports

## 6. Acceptance Criteria

1. Shows created with seats.
2. Seat map updates on booking.
3. Tickets generated with seat numbers.
4. Cannot book booked seats.
5. Occupancy per show accurate.
6. Multiple seats bookable in one transaction.

---
*End of PRD – Cinema Ticket & Seat Booking App*