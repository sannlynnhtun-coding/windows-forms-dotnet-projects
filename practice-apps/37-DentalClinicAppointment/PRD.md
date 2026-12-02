# Dental Clinic Appointment Scheduler – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Appointment scheduling system tailored for dental clinics with patient history and treatment notes.

**In Scope:**
- Patient registration
- Dentist and chair/slot management
- Appointment booking and reminders list
- Treatment notes
- Simple billing

**Out of Scope:**
- Dental charting diagrams complex
- Insurance

## 2. Target Users

- Receptionists
- Dentists
- Clinic owners

## 3. Core End-User Workflows & Features

- Register patient.
- View daily schedule by dentist.
- Book appointment in available slot.
- Record treatment performed.
- Generate bill for procedures.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Patients (... same as hospital ...);
CREATE TABLE Dentists (DentistId INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE Appointments (
    ApptId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    DentistId INTEGER,
    ApptDate TEXT,
    TimeSlot TEXT,
    Reason TEXT,
    Status TEXT
);
CREATE TABLE Treatments (
    TreatId INTEGER PRIMARY KEY,
    ApptId INTEGER,
    Procedure TEXT,
    Notes TEXT,
    Charge REAL
);
```

## 5. WinForms UI Screens & Controls

- DailyScheduleForm (DataGridView or calendar-style)
- AppointmentBookForm
- TreatmentNotesForm
- PatientHistoryForm
- BillingForm
- Dashboard

## 6. Acceptance Criteria

1. Patients and appointments managed.
2. Slots not double-booked for same dentist.
3. Treatment notes and charges recorded.
4. Daily schedule view accurate.
5. Bill includes treatment charges.
6. History searchable.

---
*End of PRD – Dental Clinic Appointment Scheduler*