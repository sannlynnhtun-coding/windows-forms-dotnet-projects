# University Dormitory & Hostel Allocation – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Allocate hostel rooms to students, track occupancy, and manage basic hostel fees or deposits.

**In Scope:**
- Hostel / block / room master
- Bed or room capacity
- Student allocation
- Vacate room
- Occupancy reports

**Out of Scope:**
- Mess management
- Complaint system

## 2. Target Users

- Hostel wardens
- Allocation office staff
- Administrators

## 3. Core End-User Workflows & Features

- Define hostels, floors, rooms, and capacity.
- Search available rooms.
- Allocate student to room/bed.
- Vacate and free the bed.
- View occupancy by hostel.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Hostels (HostelId INTEGER PRIMARY KEY, HostelName TEXT, Gender TEXT);
CREATE TABLE Rooms (
    RoomId INTEGER PRIMARY KEY,
    HostelId INTEGER,
    RoomNo TEXT,
    Capacity INTEGER,
    Occupied INTEGER DEFAULT 0
);
CREATE TABLE Allocations (
    AllocId INTEGER PRIMARY KEY,
    StudentId INTEGER,
    RoomId INTEGER,
    AllocDate TEXT,
    VacateDate TEXT,
    Status TEXT -- Active, Vacated
);
```

## 5. WinForms UI Screens & Controls

- HostelRoomMasterForm
- AvailableRoomsForm (filter by hostel)
- AllocationForm (student search + room selection)
- OccupancyReportForm (DataGridView with color coding)
- StudentHostelHistoryForm

## 6. Acceptance Criteria

1. Rooms created with capacity.
2. Allocation increases occupied count; cannot exceed capacity.
3. Vacate decreases occupied count.
4. Occupancy report accurate.
5. Student cannot have two active allocations.
6. History of allocations maintained.

---
*End of PRD – University Dormitory & Hostel Allocation*