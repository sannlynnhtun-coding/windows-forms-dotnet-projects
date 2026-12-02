# School Bus Routing & Transport Tracker – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Manage school bus routes, assign students to buses, and track basic transport fee or attendance on bus.

**In Scope:**
- Bus and route master
- Stop points
- Student-to-route assignment
- Daily bus attendance (optional simple)
- Route-wise student list

**Out of Scope:**
- Live GPS tracking
- Driver app

## 2. Target Users

- Transport in-charge
- School office staff
- Bus conductors (assisted)

## 3. Core End-User Workflows & Features

- Create buses and routes with stops.
- Assign students to a route/stop.
- Generate route-wise student list for conductor.
- Mark daily bus attendance (simple).
- Reports on students per bus.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Buses (BusId INTEGER PRIMARY KEY, BusNo TEXT, Capacity INTEGER, DriverName TEXT);
CREATE TABLE Routes (RouteId INTEGER PRIMARY KEY, RouteName TEXT, BusId INTEGER);
CREATE TABLE Stops (StopId INTEGER PRIMARY KEY, RouteId INTEGER, StopName TEXT, Sequence INTEGER);
CREATE TABLE StudentTransport (
    AssignId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    RouteId INTEGER,
    StopId INTEGER,
    IsActive INTEGER DEFAULT 1
);
CREATE TABLE BusAttendance (
    AttId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    AttDate TEXT,
    Status TEXT
);
```

## 5. WinForms UI Screens & Controls

- BusRouteMasterForm
- StudentAssignmentForm
- RouteListPrintForm (student list per route)
- BusAttendanceForm
- ReportsForm

## 6. Acceptance Criteria

1. Routes and stops defined.
2. Students assigned to route/stop.
3. Route-wise student list generates correctly.
4. Capacity warning if exceeded.
5. Basic attendance recordable.
6. Reports show students per bus/route.

---
*End of PRD – School Bus Routing & Transport Tracker*