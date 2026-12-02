# Travel Agency Tour Package System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Create and sell tour packages, manage bookings, and track payments for travel agencies.

**In Scope:**
- Package master (itinerary, price, seats)
- Customer booking
- Payment recording
- Passenger list
- Basic reports

**Out of Scope:**
- Live flight/hotel API
- Visa processing

## 2. Target Users

- Travel agents
- Agency owners
- Booking staff

## 3. Core End-User Workflows & Features

- Create tour package with details and capacity.
- Book customer on package.
- Record advance and balance payments.
- Generate passenger list.
- View package-wise bookings.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Packages (
    PackageId INTEGER PRIMARY KEY,
    PackageName TEXT,
    Destination TEXT,
    DurationDays INTEGER,
    PricePerPerson REAL,
    TotalSeats INTEGER,
    BookedSeats INTEGER DEFAULT 0,
    DepartureDate TEXT
);
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, Email TEXT
);
CREATE TABLE Bookings (
    BookingId INTEGER PRIMARY KEY,
    PackageId INTEGER,
    CustomerId INTEGER,
    NoOfPersons INTEGER,
    TotalAmount REAL,
    PaidAmount REAL,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- PackageForm
- BookingForm (package select, persons, payment)
- PaymentForm
- PassengerListForm
- ReportsForm
- Dashboard

## 6. Acceptance Criteria

1. Packages created with seat limit.
2. Booking reduces available seats.
3. Payments tracked (advance/balance).
4. Cannot overbook package.
5. Passenger list generates correctly.
6. Reports by package accurate.

---
*End of PRD – Travel Agency Tour Package System*