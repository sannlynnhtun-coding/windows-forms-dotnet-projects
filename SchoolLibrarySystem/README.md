# School Library database

## Application overview

Manage books and borrowers, handle borrowing and returns, and open circulation reports. Open [SchoolLibrarySystem.slnx](SchoolLibrarySystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](SchoolLibrarySystem/Features/Home/Dashboard) to find [Form1](SchoolLibrarySystem/Features/Home/Dashboard/Form1.cs). [Login → SignIn](SchoolLibrarySystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

The bundled SQL sample account uses username `admin` and password `admin` after the sample is imported. For any other database, use the credentials assigned there.

School Library uses its own Turso database through Dapper. To migrate an
existing installation, export a UTF-8 phpMyAdmin SQL dump with complete INSERT
statements. Run the importer from the repository root:

```powershell
python SchoolLibrarySystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\SchoolLibrarySystem\library.db"
```

The importer writes a new SQLite file, preserves existing rows, user hashes,
and auto-increment positions, and refuses to overwrite an existing database.
The bundled `dblibrary.sql` can be used for testing. Keep borrower photo files
with the existing application data when migrating.

For hosted Turso, import the converted SQLite file into a database dedicated to
School Library. Set `SCHOOL_LIBRARY_TURSO_URL` and
`SCHOOL_LIBRARY_TURSO_AUTH_TOKEN` in the application environment.
