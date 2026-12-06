## frmRegister

### Purpose
Creates a new user account.

### Key Behaviors
- `btnRegister_Click`
  - Reads `Username`, `Password`, and `Confirm Password`.
  - Validates:
    - Password and confirm password must match.
    - Password must be at least 12 characters.
    - Password must contain at least one uppercase and one lowercase letter.
  - Inserts the user into `Users` table.
  - Shows success message and closes the form.
  - Handles duplicate username by showing `Username already exists.`

- `btnCancel_Click`
  - Closes registration form and returns to login form.

### Notes
- The form calls the registration service, which uses the configured `FitnessDatabase` adapter.
