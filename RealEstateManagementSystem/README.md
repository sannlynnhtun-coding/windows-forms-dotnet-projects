# Real Estate database

## Application overview

Select a company, sign in, then use the main menu for property, accounts, and reports. Open [RealEstateManagementSystem.slnx](RealEstateManagementSystem.slnx) in Visual Studio.

## Workflow locations

In Solution Explorer, expand **Features → Home** and open the [Dashboard workflow](RealEstateManagementSystem/Features/Home/Dashboard) to find [MAINFORM](RealEstateManagementSystem/Features/Home/Dashboard/MAINFORM.cs). [Login → SignIn](RealEstateManagementSystem/Features/Login/SignIn) contains the sign-in form and authentication action.

## Sign-in

Username and password come from the selected or imported database. Use an account assigned in that database. The sign-in form suggests username `admin`. Its password comes from the selected company database.

Real Estate uses Dapper with embedded Turso. The Windows app runs as x64.
The company registry and each company have their own SQLite database file.

To convert existing Access files, use Python 3, JDK 17 or later, and the
Jackcess JARs listed in the [Bakery Inventory importer setup](../BakeryInventorySystem/README.md).
Set `REAL_ESTATE_ACCESS_PASSWORD` in the importer process environment if the
source is encrypted. The importer opens the original read-only and refuses to
overwrite an existing destination.

Convert the registry and then each company into a folder matching its name
in the registry. For example:

```powershell
$data = "$env:LOCALAPPDATA\RealEstateManagementSystem"
python RealEstateManagementSystem/import_access.py path/to/registry.mdb "$data\accountmanagement.db" path/to/jars
python RealEstateManagementSystem/import_access.py path/to/company.accdb "$data\Company Name\accountmanagement.db" path/to/jars
```

Set `REAL_ESTATE_DATA_DIRECTORY` to use a different root. The app resolves
legacy Access links from the registry to the corresponding converted company
file. New companies and in-app backups use local SQLite files.
