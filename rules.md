# Repository architecture rules

These rules apply to all 14 Windows Forms applications and their supporting projects.

The global rules at `C:/Users/Sann Lynn Htun/.codex/rules.md` apply in full. The conventions below adapt their workflow structure to these existing Windows Forms applications.

## Complete menu workflows

- Organize application behavior under `Features/<Group>/<Workflow>/`. Keep the starting screen, subsequent screens, action services, contracts, and success/failure handling for one complete menu workflow together. Keep independent workflows separate, including independent workflows hosted by a common maintenance shell.
- Put action services directly in the workflow folder as `<Workflow><ActionName>Service.cs`. Use the existing action identifier as the public service method name; do not use a generic `Execute` method or append `Async` to an agreed action identifier.
- Keep the workflow's named immutable `<ActionName>Request` and `<ActionName>Response` records in `<Workflow>Models.cs`. Keep partial WinForms entry points beside their owning services. Preserve the forms' CLR namespaces, designer event bindings, resource identities, and layouts. These hosts have no web controllers or Razor pages to introduce.
- Keep presentation, binding, confirmation dialogs, and navigation in the WinForms entry point. Business validation and database operations belong in the feature service.
- Every feature service operation returns `Shared.Result<TResponse>`. Use the supplied `EnumRespType` statuses and boolean helpers. Read `result.Data` and display `result.Message`; expected failures are results, not exceptions.
- Do not inject one action service into another or reuse workflow DTOs across unrelated workflows. Give shared lookup/calculation capabilities one explicit owner under `Shared/<Capability>/`, including their own contracts and registrations. Put domain policy used by one workflow with that workflow; keep genuinely shared domain policy under one shared owner.
- Register each action through its existing explicit `Add<ActionName>Feature()` extension and call registrations from the composition root. Register starting screens in their owning workflow. Preserve registration order and lifetimes. Do not use MediatR, Scrutor, assembly scanning, or reflection-based feature discovery in application dispatch.
- Put reusable helpers with natural receivers in each owning project's `Shared/DevCode.cs`, using `namespace Shared` and `public static class DevCode`. Group extensions by purpose, call them with receiver syntax, and retain each application's provider and null-handling behavior. Keep application-specific domain operations with their established owner.
- Inject dependencies through constructors. Services must not depend on WinForms controls or use message boxes.
- Pass cancellation tokens through asynchronous I/O. Use transactions for multi-table writes.

## Database providers

- Reference `shared/TursoDatabase/TursoDatabase.csproj` from every Windows Forms application that needs database access. Create Turso connections through its common `TursoDb` methods; delegate common command binding and table reads to the library. Keep application configuration and business-specific SQL in their existing owners. The library owns the Turso and Dapper package versions.
- Use Turso through a shared service layer in every Windows Forms application that needs database access. Forms call feature services, which use the owning application's shared database service, connection factory, or catalog under `Shared/`. Construct provider connections and resolve database configuration only in the shared owner; keep SQL and transactions out of forms. Preserve each application's database configuration, schema, data, and transaction boundaries.
- Preserve each application's existing database technology and schema during architectural refactoring unless the user requests a provider change.
- If EF Core is introduced, its context and scaffolded entities must live in a separate `<App>.Database` project. Scaffold only through `dotnet ef dbcontext scaffold` with `--no-onconfiguring`, `--context-dir`, `--output-dir Entities`, and `--force` when refreshing.
- EF Core is Database First only. Do not create Code First migrations or hardcode connection strings in `OnConfiguring`.
- Keep database entities out of feature folders. Keep connection configuration outside feature services.

## Existing applications and verification

- Preserve form layouts, embedded resource identities, report templates, data files, and existing workflows while extracting slices.
- Keep all applications on .NET 10 Windows Forms with their agreed System names and `.slnx` solutions.
- Maintain zero build warnings. Do not introduce warning suppressions to conceal architecture or compatibility problems.
- Verify changes with the affected application's build and appropriate behavior tests. For repository-wide changes, build `WindowsFormsSystem.slnx` in Debug and Release and run the runtime validation tool.
- Do not claim an application is fully migrated while SQL or business rules remain in legacy form handlers or horizontal service layers. Record outstanding work explicitly in the architecture inventory.
- Do not automatically prepend `codex/` to branch names.

The current ownership map is `architecture/workflow-ownership.json`; verify it with `python tooling/audit_architecture.py`. The earlier action-per-folder specification is preserved as historical material in `architecture/micro-feature-vertical-slice/SKILL.md`; the current global workflow rules take precedence.

## Global code formatting

- Follow the language-specific code formatting rules in `C:/Users/Sann Lynn Htun/.codex/rules.md` throughout this repository, including C# regions, blank lines, awaited results, declarations, initializers, and control flow.
- Use the repository `.editorconfig` for automatic C# whitespace formatting. Apply the remaining global formatting conventions during edits and review.
- Run `dotnet format whitespace WindowsFormsSystem.slnx --no-restore` after C# formatting changes; include `tooling/MigrationValidationSystem/MigrationValidationSystem.csproj` separately.
- Check the additional global formatting conventions with `dotnet run --project tooling/CodeFormattingSystem -- .`. Use `--write` to apply them, then run the native whitespace formatter for the solution and both tooling projects. See `tooling/CodeFormattingSystem/README.md` for the complete commands and scope.
