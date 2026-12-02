# Vaccination & Immunization Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Track vaccination schedules and administration records for children or general patients.

**In Scope:**
- Vaccine master
- Patient immunization schedule
- Record dose given
- Due / overdue alerts
- Certificate generation basic

**Out of Scope:**
- National registry integration
- Cold chain monitoring

## 2. Target Users

- Clinic nurses
- Pediatricians
- Health workers

## 3. Core End-User Workflows & Features

- Define vaccines and recommended schedule.
- Register patient and generate schedule.
- Record administered dose with date and batch.
- View due and overdue vaccines.
- Print immunization record.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Vaccines (
    VaccineId INTEGER PRIMARY KEY,
    Name TEXT, RecommendedAgeMonths INTEGER, DosesRequired INTEGER
);
CREATE TABLE Patients (...);
CREATE TABLE Immunizations (
    ImmId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    VaccineId INTEGER,
    DoseNumber INTEGER,
    GivenDate TEXT,
    BatchNo TEXT,
    NextDueDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- VaccineMasterForm
- PatientScheduleForm
- RecordDoseForm
- DueOverdueForm (DataGridView with color)
- CertificatePreviewForm
- Dashboard

## 6. Acceptance Criteria

1. Vaccines and schedules defined.
2. Doses recorded with date and batch.
3. Next due date calculated or set.
4. Due/overdue list accurate.
5. Immunization record printable.
6. History complete per patient.

---
*End of PRD – Vaccination & Immunization Tracker*