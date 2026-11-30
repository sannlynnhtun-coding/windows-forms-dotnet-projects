# Library Management database

Library Management uses its own Turso database through Dapper. To migrate an
existing installation, export a UTF-8 phpMyAdmin SQL dump with complete INSERT
statements. Run the importer from the repository root:

```powershell
python LibraryManagementSystem/import_mysql_dump.py path/to/export.sql "$env:LOCALAPPDATA\LibraryManagementSystem\library.db"
```

The importer writes a new SQLite file, preserves existing rows, user hashes,
and auto-increment positions, and refuses to overwrite an existing database.
The bundled `sourcecodester_dblibrary.sql` can be used for testing. Keep borrower photo files
with the existing application data when migrating.

For hosted Turso, import the converted SQLite file into a database dedicated to
Library Management. Set `LIBRARY_MANAGEMENT_TURSO_URL` and
`LIBRARY_MANAGEMENT_TURSO_AUTH_TOKEN` in the application environment.
