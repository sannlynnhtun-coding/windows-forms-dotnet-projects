## frmActivityList

### Purpose
Shows activity history, period-based goal summary, and allows deleting all activity history for current user.

### Data Binding (`BindData`)
- Uses current session user's goal period.
- Applies date filter by period:
  - `Daily`: today
  - `Weekly`: Monday to Sunday (local time)
  - `All-time`: no date filter
- Loads:
  - Filtered activity rows for grid
  - User goal (`GoalCalories`) and period (`GoalPeriod`)
  - Period total calories from filtered activities

### UI Summary
- Displays:
  - `<Period> Goal`
  - `<Period> Calories Burned`
- Goal status message:
  - Goal not set
  - Goal achieved
  - Goal not achieved yet

### Delete All History (`button1_Click`)
- Shows warning confirmation.
- If confirmed:
  - Deletes all `Activities` rows for current user.
  - Resets `Users.TotalCaloriesBurned` to `0`.
  - Refreshes report data.

### Notes
- Grid includes activity date and calories burned for clearer review.
