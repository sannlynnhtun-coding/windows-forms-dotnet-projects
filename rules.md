# Repository architecture rules

These rules apply to all 13 Windows Forms applications and their supporting projects.

## Micro-feature vertical slices

- Organize application behavior by concrete use case under `Features/<ActionName>/`. A folder represents one action, not an entire domain or an assortment of CRUD operations.
- Keep each feature's immutable request and response records, business service, registration, and thin WinForms entry point together. Use `<ActionName>Request`, `<ActionName>Response`, and `<ActionName>Service`.
- Keep presentation, binding, confirmation dialogs, and navigation in the WinForms entry point. Business validation and database operations belong in the feature service.
- Every feature service operation returns `Shared.Result<TResponse>`. Use the supplied `EnumRespType` statuses and boolean helpers. Read `result.Data` and display `result.Message`; expected failures are results, not exceptions.
- Do not share feature request/response DTOs or inject one feature service into another. Put reusable domain rules and focused infrastructure in `Shared/`.
- Register each feature through an explicit `Add<ActionName>Feature()` extension and call registrations from the composition root. Do not use MediatR, Scrutor, assembly scanning, or reflection-based feature discovery.
- Inject dependencies through constructors. Services must not depend on WinForms controls or use message boxes.
- Pass cancellation tokens through asynchronous I/O. Use transactions for multi-table writes.

## Database providers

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

The source specification is preserved in `architecture/micro-feature-vertical-slice/SKILL.md`.

## Global code formatting

- Follow the language-specific code formatting rules in `C:/Users/Sann Lynn Htun/.codex/rules.md` throughout this repository, including C# regions, blank lines, awaited results, declarations, initializers, and control flow.
- Use the repository `.editorconfig` for automatic C# whitespace formatting. Apply the remaining global formatting conventions during edits and review.
- Run `dotnet format whitespace WindowsFormsSystem.slnx --no-restore` after C# formatting changes; include `tooling/MigrationValidationSystem/MigrationValidationSystem.csproj` separately.
- Check the additional global formatting conventions with `dotnet run --project tooling/CodeFormattingSystem -- .`. Use `--write` to apply them, then run the native whitespace formatter for the solution and both tooling projects. See `tooling/CodeFormattingSystem/README.md` for the complete commands and scope.
