# Leave Management database

## Application overview

Manage employees, leave entitlements and requests, and review leave reports from Home. Open [LeaveManagementSystem.slnx](LeaveManagementSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](LeaveManagementSystem/Features/Home/Dashboard) to find [Form1](LeaveManagementSystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](LeaveManagementSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled SQL sample account uses username `admin` and password `admin` after the sample is imported. For any other database, use the credentials assigned there.

Leave Management uses its own Turso database through Dapper. For local use,
export the existing Leave Management database as a UTF-8 phpMyAdmin SQL dump
with complete INSERT statements, then run this from the repository root:

```powershell
python LeaveManagementSystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\LeaveManagementSystem\leave.db"
```

The importer creates a new file, preserves the table rows and auto-increment
positions, and refuses an existing output path. Existing user hashes and
numbering counters are imported as stored. The bundled `db_leave.sql` is
suitable for testing. It does not contain the `applicationcode` counter, so
leave submission still requires that counter to be configured. When migrating
a live installation, copy its configured counter with the rest of the data.

For hosted Turso, import the converted SQLite file into a database dedicated to
Leave Management. Set `LEAVE_MANAGEMENT_TURSO_URL` and
`LEAVE_MANAGEMENT_TURSO_AUTH_TOKEN` in the application's environment.
