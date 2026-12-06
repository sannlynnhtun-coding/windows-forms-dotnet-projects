# Payroll database

## Application overview

Manage employee and payroll records and open payslips and payroll reports. Open [PayrollSystem.slnx](PayrollSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](PayrollSystem/Features/Home/Dashboard) to find [Form1](PayrollSystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](PayrollSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled SQL sample account uses username `admin` and password `admin` after the sample is imported. For any other database, use the credentials assigned there.

Payroll uses a dedicated Turso database through Dapper. To migrate an existing
installation, export a UTF-8 phpMyAdmin SQL dump with complete INSERT statements.
Run this from the repository root:

```powershell
python PayrollSystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\PayrollSystem\payroll.db"
```

The importer creates a new SQLite file, preserves existing rows, user hashes,
and auto-increment positions, and refuses an existing output path. The bundled
`payrolldb.sql` can be used for testing.

For hosted Turso, import the converted SQLite file into a database dedicated to
Payroll. Set `PAYROLL_TURSO_URL` and `PAYROLL_TURSO_AUTH_TOKEN` in the
application environment.
