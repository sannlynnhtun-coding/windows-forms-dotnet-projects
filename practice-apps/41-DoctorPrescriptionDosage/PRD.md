# Doctor Prescription & Dosage Generator – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Help doctors quickly generate standardized prescriptions with dosage instructions, print or save them, and maintain a basic patient medication history.

**In Scope (MVP):**
- Patient quick select / registration
- Medicine master with default dosage
- Prescription builder (medicine + dosage + duration + instructions)
- Printable / PDF prescription
- Basic history of past prescriptions

**Out of Scope:**
- Drug interaction checking
- Full EMR
- E-prescription regulatory compliance

## 2. Target Users

- Doctors / Physicians
- Clinic assistants
- Small clinic owners

## 3. Core End-User Workflows & Features

- Select or add patient.
- Search medicine and add to prescription with dosage, frequency, duration.
- Add general advice / notes.
- Generate and print prescription.
- View patient’s previous prescriptions.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Patients (
    PatientId INTEGER PRIMARY KEY,
    Name TEXT, Age INTEGER, Gender TEXT, Phone TEXT
);
CREATE TABLE Medicines (
    MedicineId INTEGER PRIMARY KEY,
    Name TEXT, GenericName TEXT,
    DefaultDosage TEXT, DefaultFrequency TEXT
);
CREATE TABLE Prescriptions (
    PrescId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    PrescDate TEXT,
    DoctorName TEXT,
    Notes TEXT
);
CREATE TABLE PrescItems (
    ItemId INTEGER PRIMARY KEY,
    PrescId INTEGER,
    MedicineId INTEGER,
    Dosage TEXT,
    Frequency TEXT,
    Duration TEXT,
    Instructions TEXT
);
```

## 5. WinForms UI Screens & Controls

- PatientSelectForm
- PrescriptionBuilderForm (medicine search TextBox, DataGridView of items, dosage fields)
- MedicineMasterForm
- PrescriptionPreview / PrintForm
- PatientHistoryForm
- Dashboard

## 6. Acceptance Criteria

1. Medicines can be added with default dosage.
2. Prescription built by adding multiple medicines.
3. Dosage, frequency, and duration saved correctly.
4. Prescription printable with patient and doctor details.
5. Past prescriptions viewable for a patient.
6. Data persists across sessions.

---
*End of PRD – Doctor Prescription & Dosage Generator*