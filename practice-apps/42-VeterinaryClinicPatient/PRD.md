# Veterinary Clinic Patient Records – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Maintain pet and owner records, appointments, and visit notes for veterinary clinics.

**In Scope:**
- Owner and pet registration
- Appointment booking
- Visit / treatment notes
- Vaccination reminders basic
- Simple billing

**Out of Scope:**
- Full medical imaging
- Inventory of medicines complex

## 2. Target Users

- Veterinarians
- Reception staff
- Clinic owners

## 3. Core End-User Workflows & Features

- Register owner and their pets.
- Book appointment for a pet.
- Record visit notes, diagnosis, and treatment.
- View pet history.
- Generate consultation bill.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Owners (
    OwnerId INTEGER PRIMARY KEY,
    Name TEXT, Phone TEXT, Address TEXT
);
CREATE TABLE Pets (
    PetId INTEGER PRIMARY KEY,
    OwnerId INTEGER,
    Name TEXT, Species TEXT, Breed TEXT,
    DOB TEXT, Gender TEXT, Color TEXT
);
CREATE TABLE Appointments (
    ApptId INTEGER PRIMARY KEY,
    PetId INTEGER,
    ApptDate TEXT, TimeSlot TEXT, Reason TEXT, Status TEXT
);
CREATE TABLE Visits (
    VisitId INTEGER PRIMARY KEY,
    ApptId INTEGER,
    Notes TEXT, Diagnosis TEXT, Treatment TEXT, VisitDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- OwnerPetRegistrationForm
- AppointmentForm
- VisitNotesForm
- PetHistoryForm (timeline or list)
- BillingForm
- Dashboard (today’s appointments)

## 6. Acceptance Criteria

1. Owners and multiple pets registered.
2. Appointments booked for specific pets.
3. Visit notes saved and linked to pet.
4. Full history viewable per pet.
5. Simple bill generated.
6. Search by owner name or pet name works.

---
*End of PRD – Veterinary Clinic Patient Records*