# Global C# formatting checks

Run from the repository root:

```powershell
dotnet run --project tooling/CodeFormattingSystem -- .
```

Use `--write` to apply the checked conventions, then run the native formatter:

```powershell
dotnet run --project tooling/CodeFormattingSystem -- . --write
dotnet format whitespace WindowsFormsSystem.slnx --no-restore
dotnet format whitespace tooling/MigrationValidationSystem/MigrationValidationSystem.csproj --no-restore
dotnet format whitespace tooling/CodeFormattingSystem/CodeFormattingSystem.csproj --no-restore
dotnet run --project tooling/CodeFormattingSystem -- .
```

The check covers maintained C# sources, including checked-in designers and validation tooling. It excludes SDK output, artifacts, and downloaded source archives. It uses the selected SDK's bundled Roslyn libraries without a third-party package.

The additional conventions cover object initializers, long parameter and argument lists, fluent chains, property accessors, declaration spacing, guards, switch sections, related setup statements, and region layout. A 120-character line guides wrapping; this is a repository choice for the global rules' qualitative definition of a long declaration or chain. Comments and executable tokens are preserved, and the tool rejects syntax errors or token changes before writing each file.

The checker supplements `dotnet format`. Run `python tooling/audit_architecture.py` for checked workflow ownership, action naming, reusable helper placement, and resource identity rules. Review new ownership decisions, await-result handling, nullable behavior, and business policy when relevant code changes.

`Shared/DevCode.cs` in each project with string validation provides receiver-style checks. `IsNullOrEmpty()` includes whitespace. `IsNullOrZeroLength()` retains the original whitespace-sensitive behavior where existing code used `string.IsNullOrEmpty()`, including passwords. Both preserve nullable flow annotations.
