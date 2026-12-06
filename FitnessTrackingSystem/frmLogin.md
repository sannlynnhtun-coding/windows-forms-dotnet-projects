## frmLogin

### Purpose
Authenticates a user and opens the main dashboard (`frmMain`).

### Key Behaviors
- `btnLogin_Click`
  - Reads `txtUsername` and `txtPassword`.
  - Validates required inputs:
    - Username cannot be empty.
    - Password cannot be empty.
  - Queries `Users` table by username and password.
  - On success:
    - Creates `User` object (`Id`, `Username`, `GoalCalories`, `TotalCaloriesBurned`, `GoalPeriod`).
    - Passes it to the dashboard.
    - Opens `frmMain` as dialog.
  - On failure:
    - Shows `Invalid username or password.` message.

- `linkLabel1_LinkClicked`
  - Opens `frmRegister`.
  - Returns to login screen after registration form closes.

- Keyboard shortcuts
  - `txtUsername_KeyDown` with Enter: moves focus to password.
  - `txtPassword_KeyDown` with Enter: triggers login.

### Notes
- The `FitnessDatabase` adapter uses local SQLite-compatible storage by default.
- This form is the app startup form from `Program.Main()`.
