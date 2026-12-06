## frmGoal

### Purpose
Sets calorie goal amount and active goal period.

### UI Controls
- `cboGoalPeriod`: `Daily`, `Weekly`, `All-time`
- `txtGoal`: goal calories

### Key Behaviors
- On form load:
  - Loads current user's goal period into combo box.
  - Loads existing goal calories into text box.

- `btnSaveGoal_Click`
  - Validates that period is selected.
  - Validates goal is a positive integer (`> 0`).
  - Updates `Users` table:
    - `GoalCalories`
    - `GoalPeriod`
  - Updates in-memory session user and closes form with success message.

### Notes
- Goal is single active goal, not three separate stored goals.
