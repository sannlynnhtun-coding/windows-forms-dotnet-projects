# Inpatient Ward & Bed Allocation App – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Allocate and track hospital beds in wards for inpatients, including admission and discharge.

**In Scope:**
- Ward and bed master
- Patient admission
- Bed allocation
- Transfer between beds/wards
- Discharge
- Occupancy dashboard

**Out of Scope:**
- Nursing notes detailed
- Billing integration full

## 2. Target Users

- Admission desk staff
- Ward nurses / in-charge
- Hospital administrators

## 3. Core End-User Workflows & Features

- Define wards and beds with status.
- Admit patient and assign available bed.
- Transfer patient to another bed.
- Discharge patient and free bed.
- View real-time occupancy.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Wards (
    WardId INTEGER PRIMARY KEY,
    WardName TEXT, WardType TEXT -- General, ICU, Private
);
CREATE TABLE Beds (
    BedId INTEGER PRIMARY KEY,
    WardId INTEGER,
    BedNo TEXT,
    Status TEXT -- Available, Occupied, Maintenance
);
CREATE TABLE Admissions (
    AdmissionId INTEGER PRIMARY KEY,
    PatientId INTEGER,
    BedId INTEGER,
    AdmitDate TEXT,
    DischargeDate TEXT,
    Status TEXT -- Admitted, Discharged
);
```

## 5. WinForms UI Screens & Controls

- WardBedMasterForm
- AdmissionForm (patient select + available beds grid)
- TransferForm
- DischargeForm
- OccupancyDashboard (colored bed grid or DataGridView)
- Reports

## 6. Acceptance Criteria

1. Beds created and status tracked.
2. Admission assigns bed and marks Occupied.
3. Cannot assign occupied bed.
4. Discharge frees the bed.
5. Transfer updates bed status correctly.
6. Occupancy view accurate.

---
*End of PRD – Inpatient Ward & Bed Allocation App*