## frmActivity

### Purpose
Records a new workout activity and its calories burned.

### Activity and Intensity
- Activity is selected by radio buttons (`Walking`, `Running`, `Swimming`, `Dancing`, `Rope Jump`, `Bicycling`).
- Intensity is selected by radio buttons (`Normal`, `Moderate`, `Intense`).
- MET value is chosen from `activityIntensities` map by activity + intensity.

### Dynamic UI
- `UpdateActivityDetails()` updates metric label and unit by selected activity:
  - Example: `Lap Count`, `Step Count`, `Heart Rate`.

### Save Behavior (`btnRecordActivity_Click`)
- Validates required selections:
  - Activity must be selected.
  - Intensity must be selected.
- Validates numeric inputs:
  - `Metric2` must be positive number.
  - `Duration` (`Metric3`) must be positive number.
- Calculates calories:
  - `(durationInMinutes * (MET * 3.5 * weight)) / 200`
  - Current fixed weight in form: `60`.
- Inserts row into `Activities` with:
  - activity, metrics, calories, and `ActivityDate = DateTime.Now`
- Updates `Users.TotalCaloriesBurned` for current user.
- Disables save button during save attempt to reduce duplicate submit.
