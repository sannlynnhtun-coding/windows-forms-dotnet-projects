# Salon & Beauty Parlor Appointment App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Schedule appointments for salon services and manage basic billing.

**In Scope:**
- Service catalog
- Staff / stylist list
- Appointment booking
- Service completion and billing
- Daily schedule

**Out of Scope:**
- Inventory of products complex
- Loyalty program

## 2. Target Users

- Salon receptionists
- Stylists
- Owners

## 3. Core End-User Workflows & Features

- Define services and prices.
- Book appointment with stylist and time.
- View daily schedule.
- Mark completed and generate bill.
- Customer history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Services (
    ServiceId INTEGER PRIMARY KEY,
    Name TEXT, DurationMinutes INTEGER, Price REAL
);
CREATE TABLE Staff (
    StaffId INTEGER PRIMARY KEY,
    Name TEXT, Specialty TEXT
);
CREATE TABLE Appointments (
    ApptId INTEGER PRIMARY KEY,
    CustomerName TEXT, Phone TEXT,
    StaffId INTEGER,
    ApptDate TEXT, TimeSlot TEXT,
    ServiceId INTEGER,
    Status TEXT, Total REAL
);
```

## 5. WinForms UI Screens & Controls

- ServiceMasterForm
- AppointmentBookForm
- DailyScheduleForm
- BillingForm
- CustomerHistoryForm

## 6. Acceptance Criteria

1. Services and staff defined.
2. Appointments booked without double-booking stylist.
3. Daily schedule viewable.
4. Bill generated on completion.
5. Status updated.
6. Customer contact stored.

---
*End of PRD – Salon & Beauty Parlor Appointment App*