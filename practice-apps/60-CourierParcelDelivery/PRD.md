# Courier & Parcel Delivery Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage courier bookings, tracking status, and delivery for local or small courier services.

**In Scope:**
- Booking / consignment creation
- Status updates (Booked, Picked, In Transit, Delivered)
- Tracking by consignment number
- Delivery proof notes
- Reports

**Out of Scope:**
- Live GPS
- Multi-hub complex routing

## 2. Target Users

- Courier booking staff
- Delivery agents (status update)
- Managers

## 3. Core End-User Workflows & Features

- Create consignment with sender/receiver details.
- Generate tracking number.
- Update status at each stage.
- Mark delivered with notes.
- Search by tracking number.
- Daily dispatch list.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Consignments (
    ConsignmentId INTEGER PRIMARY KEY,
    TrackingNo TEXT UNIQUE,
    SenderName TEXT, SenderPhone TEXT, SenderAddress TEXT,
    ReceiverName TEXT, ReceiverPhone TEXT, ReceiverAddress TEXT,
    Weight REAL, Charge REAL,
    BookingDate TEXT,
    Status TEXT,
    DeliveryDate TEXT,
    DeliveryNotes TEXT
);
CREATE TABLE StatusHistory (
    HistoryId INTEGER PRIMARY KEY,
    ConsignmentId INTEGER,
    Status TEXT,
    UpdateTime TEXT,
    Remarks TEXT
);
```

## 5. WinForms UI Screens & Controls

- BookingForm
- TrackingSearchForm
- StatusUpdateForm
- DeliveryForm
- DispatchListForm
- Reports
- Dashboard

## 6. Acceptance Criteria

1. Consignment created with unique tracking number.
2. Status history recorded.
3. Tracking search returns current status and history.
4. Delivery marks final status.
5. Charge calculated or entered.
6. Reports by status and date available.

---
*End of PRD – Courier & Parcel Delivery Management*