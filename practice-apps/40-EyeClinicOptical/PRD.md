# Eye Clinic & Optical Shop Management – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage eye clinic appointments, prescriptions, and optical shop sales (frames, lenses) in one desktop system.

**In Scope:**
- Patient registration and eye exam notes
- Spectacle prescription recording
- Optical product inventory (frames, lenses)
- Sales billing for glasses
- Appointment scheduling

**Out of Scope:**
- Advanced refraction calculation tools
- Insurance

## 2. Target Users

- Optometrists
- Optical shop staff
- Receptionists
- Clinic owners

## 3. Core End-User Workflows & Features

- Register patient and book appointment.
- Record prescription (SPH, CYL, AXIS for both eyes).
- Sell frames and lenses linked to prescription.
- Manage frame stock.
- Generate invoice.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Patients (...);
CREATE TABLE Prescriptions (
    PrescId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    ExamDate TEXT,
    RE_SPH REAL, RE_CYL REAL, RE_AXIS INTEGER,
    LE_SPH REAL, LE_CYL REAL, LE_AXIS INTEGER,
    Notes TEXT
);
CREATE TABLE Frames (
    FrameId INTEGER PRIMARY KEY,
    Model TEXT, Brand TEXT, Price REAL, StockQty INTEGER
);
CREATE TABLE Sales (
    SaleId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    PrescId INTEGER,
    FrameId INTEGER,
    LensPrice REAL,
    Total REAL,
    SaleDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- PatientForm
- AppointmentForm
- PrescriptionForm (numeric fields for power)
- OpticalInventoryForm
- BillingForm (select frame + lens charges)
- Reports

## 6. Acceptance Criteria

1. Patients and prescriptions recorded accurately.
2. Frame stock managed.
3. Sale linked to prescription and reduces frame stock.
4. Invoice generated with prescription details.
5. Appointment list available.
6. Search patient history including past prescriptions.

---
*End of PRD – Eye Clinic & Optical Shop Management*