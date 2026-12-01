# Repository instructions

Read and follow [rules.md](rules.md) before changing any project in this repository.
Do not automatically prepend `codex/` to Git branch names; use the user's exact requested name.

## Turso shared service flow

All Windows Forms applications that need database access must reference the common class library at `shared/TursoDatabase/TursoDatabase.csproj`. Use its `TursoDb` methods for provider connection creation and common database commands rather than duplicating infrastructure. Forms call their owning feature services; feature services use the application's database adapter, connection factory, or catalog under `Shared/`. Keep connection configuration in the application adapter, and keep SQL and transactions out of forms. Each application retains its own database configuration and data. See `shared/TursoDatabase/README.md` for method contracts and ownership.

## WinForms UI & Split Forms

- Prototype each project's UI in **HTML + Tailwind CSS + jQuery** first, then apply the approved visual design to Windows Forms.
- **Split forms**: Keep each distinct screen (e.g., `LoginForm`, `DashboardForm`, `BillingForm`, `ProductListForm`, `ReportsForm`) in its own dedicated `Form` class file rather than combining unrelated screens into a single form.
