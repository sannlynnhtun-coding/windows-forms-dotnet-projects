# Pomodoro Focus Timer & Alarm Clock – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Pomodoro technique timer with customizable work/break intervals and simple alarm clock, plus session history.

**In Scope:**
- Work and break timers
- Start/pause/reset
- Sound notification
- Daily session count
- Alarm clock basic

**Out of Scope:**
- Task integration advanced
- Cloud sync

## 2. Target Users

- Students
- Professionals
- Anyone seeking focus

## 3. Core End-User Workflows & Features

- Set work and break durations.
- Start Pomodoro cycle.
- Get notified on completion.
- Track completed sessions.
- Set one-time or daily alarm.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Sessions (
    SessionId INTEGER PRIMARY KEY,
    SessionDate TEXT,
    WorkMinutes INTEGER,
    Completed INTEGER
);
CREATE TABLE Alarms (
    AlarmId INTEGER PRIMARY KEY,
    AlarmTime TEXT,
    Label TEXT,
    IsActive INTEGER
);
```

## 5. WinForms UI Screens & Controls

- TimerForm (large time Label, Start/Pause/Reset buttons)
- SettingsForm (durations)
- SessionHistoryForm
- AlarmForm
- System tray optional

## 6. Acceptance Criteria

1. Timer counts down accurately.
2. Switches between work and break.
3. Notification plays on end.
4. Sessions logged.
5. Alarm triggers at set time.
6. Pause and reset work.

---
*End of PRD – Pomodoro Focus Timer & Alarm Clock*