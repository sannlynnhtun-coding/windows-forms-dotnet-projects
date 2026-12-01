# Repository instructions

Read and follow [rules.md](rules.md) before changing any project in this repository.
Do not automatically prepend `codex/` to Git branch names; use the user's exact requested name.

## Turso shared service flow

All Windows Forms applications that need database access must use Turso through a shared service layer. Forms call their owning feature services; feature services use the application's shared database service, connection factory, or catalog under `Shared/`. Keep provider construction and connection configuration in that shared owner, and keep SQL and transactions out of forms. Each application retains its own database configuration and data.
