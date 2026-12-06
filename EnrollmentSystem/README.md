# Enrollment database

## Application overview

Manage student enrollment, programs, subjects, and class records from the main menu. Open [EnrollmentSystem.slnx](EnrollmentSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](EnrollmentSystem/Features/Home/Dashboard) to find [Form1](EnrollmentSystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](EnrollmentSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled SQL sample account uses username `admin` and password `admin` after the sample is imported. For any other database, use the credentials assigned there.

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
