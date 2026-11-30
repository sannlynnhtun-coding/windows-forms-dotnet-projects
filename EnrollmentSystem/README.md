# Enrollment database

Enrollment uses a dedicated Turso database through Dapper. To migrate an existing
installation, export a UTF-8 phpMyAdmin SQL dump with complete INSERT statements.
Run this from the repository root:

```powershell
python EnrollmentSystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\EnrollmentSystem\enrollment.db"
```

The importer creates a new SQLite file, preserves existing rows, user hashes,
and auto-increment positions, and refuses an existing output path. The bundled
`dbenrolment.sql` can be used for testing.

For hosted Turso, import the converted SQLite file into a database dedicated to
Enrollment. Set `ENROLLMENT_TURSO_URL` and `ENROLLMENT_TURSO_AUTH_TOKEN` in the
application environment.
