# Alumni Directory & Event Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Maintain an alumni directory and manage alumni events (registration, attendance).

**In Scope:**
- Alumni profile (graduation year, current job, contact)
- Search and filter directory
- Event creation
- Alumni registration for events
- Attendance marking

**Out of Scope:**
- Donation tracking complex
- Social network features

## 2. Target Users

- Alumni relations office
- Event coordinators
- Administrators

## 3. Core End-User Workflows & Features

- Add/update alumni records.
- Search alumni by year, name, location.
- Create event with date and venue.
- Register alumni for event.
- Mark attendance on event day.
- Generate attendee list.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Alumni (
    AlumniId INTEGER PRIMARY KEY,
    Name TEXT,
    GraduationYear INTEGER,
    Program TEXT,
    CurrentCompany TEXT,
    Designation TEXT,
    Email TEXT, Phone TEXT,
    City TEXT
);
CREATE TABLE Events (
    EventId INTEGER PRIMARY KEY,
    EventName TEXT,
    EventDate TEXT,
    Venue TEXT,
    Description TEXT
);
CREATE TABLE EventRegistrations (
    RegId INTEGER PRIMARY KEY,
    EventId INTEGER,
    AlumniId INTEGER,
    RegDate TEXT,
    Attended INTEGER DEFAULT 0
);
```

## 5. WinForms UI Screens & Controls

- AlumniDirectoryForm (DataGridView + advanced search)
- AlumniProfileForm
- EventForm
- RegistrationForm
- AttendanceMarkingForm
- ReportsForm

## 6. Acceptance Criteria

1. Alumni records added and searchable.
2. Events created.
3. Registrations recorded without duplicates.
4. Attendance can be marked.
5. Attendee list generates correctly.
6. Filters work on directory.

---
*End of PRD – Alumni Directory & Event Manager*