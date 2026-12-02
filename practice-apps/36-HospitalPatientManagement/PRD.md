# Hospital Patient Management System – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Basic patient registration, appointment, and visit recording for small clinics or hospital OPDs.

**In Scope:**
- Patient master (demographics)
- Appointment booking
- Visit / consultation notes (simple)
- Doctor list
- Basic billing for consultation

**Out of Scope:**
- Inpatient ward management
- Full EMR with labs
- Insurance claims

## 2. Target Users

- Reception staff
- Doctors
- Clinic administrators

## 3. Core End-User Workflows & Features

- Register new patient.
- Book appointment with doctor and time slot.
- Mark visit completed and add notes.
- Generate simple consultation bill.
- Search patient history.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Patients (
    PatientId INTEGER PRIMARY KEY,
    PatientNo TEXT UNIQUE,
    Name TEXT,
    DOB TEXT, Gender TEXT,
    Phone TEXT, Address TEXT,
    RegistrationDate TEXT
);
CREATE TABLE Doctors (
    DoctorId INTEGER PRIMARY KEY,
    Name TEXT, Specialty TEXT
);
CREATE TABLE Appointments (
    ApptId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    DoctorId INTEGER,
    ApptDate TEXT,
    TimeSlot TEXT,
    Status TEXT -- Booked, Completed, Cancelled
);
CREATE TABLE Visits (
    VisitId INTEGER PRIMARY KEY,
    ApptId INTEGER,
    Notes TEXT,
    Diagnosis TEXT,
    VisitDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- PatientRegistrationForm
- AppointmentBookingForm (calendar or date + slot ComboBox)
- VisitNotesForm
- PatientHistoryForm
- BillingForm (consultation fee)
- Dashboard (today’s appointments)

## 6. Acceptance Criteria

1. Patient registered with unique number.
2. Appointment booked without double-booking same slot (basic).
3. Visit notes saved against appointment.
4. Patient history viewable.
5. Simple bill generated.
6. Search by name or phone works.

---
*End of PRD – Hospital Patient Management System*