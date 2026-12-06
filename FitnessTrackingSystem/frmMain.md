## frmMain

### Purpose
Main dashboard after login. Shows progress and charts based on the active goal period.

### Data Loading
- `LoadData()`
  - Reloads current user from `Users`.
  - Reads `GoalCalories` and `GoalPeriod`.
  - Calculates period calories via `GetCaloriesBurnedForPeriod(...)`.
  - Updates dashboard labels:
    - Period calories burned
    - Period goal progress (`current / goal`)
  - Loads charts for the selected period.

### Goal Period Logic
- `BuildActivityDateFilter(...)` builds date filters for activity queries:
  - `Daily`: today
  - `Weekly`: Monday to Sunday (local time)
  - `All-time`: no date filter

### Chart Behavior
- `LoadCaloriesBurnedCharts(...)`
  - Loads activity totals for selected period.
  - Shows bar chart and pie chart by activity.
  - Shows empty-state message when no data for selected period.

### Menu Actions
- `setGoalToolStripMenuItem_Click`: opens `frmGoal`, then reloads dashboard.
- `recordActivityToolStripMenuItem_Click`: opens `frmActivity`, then reloads dashboard.
- `reportToolStripMenuItem_Click`: opens `frmActivityList`, then reloads dashboard.
- `logoutToolStripMenuItem_Click`: clears session and opens login form.
- `exitToolStripMenuItem_Click`: confirms and exits app.
