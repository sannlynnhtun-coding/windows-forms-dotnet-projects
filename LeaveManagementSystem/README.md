# Leave Management database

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
