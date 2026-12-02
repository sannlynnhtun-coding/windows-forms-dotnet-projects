# Task & Kanban Project Manager – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop Kanban-style task and project management for individuals or small teams.

**In Scope:**
- Projects and boards
- Tasks with status (To Do, In Progress, Done)
- Drag-like or button move between columns
- Priority and due date
- Simple assignment

**Out of Scope:**
- Real-time collaboration
- Gantt charts

## 2. Target Users

- Project managers
- Freelancers
- Small teams

## 3. Core End-User Workflows & Features

- Create project.
- Add tasks to columns.
- Move tasks between statuses.
- Set priority and due date.
- Filter and search tasks.
- Project progress view.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Projects (
    ProjectId INTEGER PRIMARY KEY,
    ProjectName TEXT,
    Description TEXT,
    CreatedDate TEXT
);
CREATE TABLE Tasks (
    TaskId INTEGER PRIMARY KEY,
    ProjectId INTEGER,
    Title TEXT,
    Description TEXT,
    Status TEXT, -- ToDo, InProgress, Done
    Priority TEXT,
    DueDate TEXT,
    AssignedTo TEXT
);
```

## 5. WinForms UI Screens & Controls

- ProjectListForm
- KanbanBoardForm (three panels or FlowLayoutPanels with task cards as UserControls or ListBoxes)
- TaskEditForm
- FilterForm
- Dashboard

## 6. Acceptance Criteria

1. Projects and tasks created.
2. Tasks movable between statuses.
3. Priority and due date saved.
4. Filters work.
5. Done tasks countable for progress.
6. Data persists.

---
*End of PRD – Task & Kanban Project Manager*