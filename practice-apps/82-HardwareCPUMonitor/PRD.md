# System Hardware & CPU Monitor – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Monitor CPU, memory, disk, and basic system info in real time, with optional logging.

**In Scope:**
- Real-time CPU usage
- Memory usage
- Disk space
- Process list basic
- Historical log optional

**Out of Scope:**
- GPU monitoring advanced
- Network detailed
- Remote monitoring

## 2. Target Users

- Power users
- IT support
- Developers

## 3. Core End-User Workflows & Features

- View live gauges or labels for CPU/RAM.
- Refresh system info.
- List top processes.
- Optional log snapshots to DB.
- Export simple report.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE SystemLogs (
    LogId INTEGER PRIMARY KEY,
    LogTime TEXT,
    CpuPercent REAL,
    MemoryUsedMB REAL,
    MemoryTotalMB REAL,
    DiskFreeGB REAL
);
```

## 5. WinForms UI Screens & Controls

- DashboardForm (Labels, ProgressBars for CPU/RAM)
- ProcessListForm (DataGridView)
- LogViewerForm
- Timer for refresh
- Settings (refresh interval)

## 6. Acceptance Criteria

1. CPU and memory values update live.
2. Disk info accurate.
3. Process list shows running processes.
4. Logging saves snapshots if enabled.
5. UI remains responsive.
6. Values match Task Manager roughly.

---
*End of PRD – System Hardware & CPU Monitor*