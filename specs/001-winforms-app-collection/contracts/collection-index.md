# Collection Index and Runtime Inventory Contract

## Product index

Implement collection/applications.json as the authoritative product index with schemaVersion = 1 and titles = exactly 100 entries. Each entry follows TitleEntry in data-model.md and preserves ID, exactTitle and category from capability-matrix.md. Generate collection/README.md from this data and fail its check mode when the readable index drifts. Do not derive titles from folder names or discover production features by reflection.

Status values are exactly `Planned`, `In progress`, `Blocked`, `Accepted`. Newly registered titles start Planned even when a legacy application builds. Blocked requires a nonempty blockedReason. Accepted requires existing projectPath/instructionsPath/entryAction and at least one evidence file covering matrix positive, negative, failure and applicable restart/retry cases. Evidence must reference the delivered source commit. Counts are derived by category and status; migration architectural status is not a substitute.

For Planned entries, plannedHost/workflow/entryAction may name future artifacts and implementedHost/projectPath/instructionsPath remain null. A README must label these as planned, with no broken clickable launch links. When implementation begins populate real paths. A title may map to a legacy primary application only after its gaps are resolved without violating preserved schema/provider rules; record a companion fallback explicitly.

## Build/runtime inventory

Keep migration-projects.json as the single build application inventory. New optional fields: startupForm (fully qualified CLR name), targetFramework (default net10.0-windows), runtimeIdentifier (nullable), validationProfile (legacy or practice). Preserve all original entry names, namespaces, project paths, solution paths and defaults. For practice entries, startupForm is explicit, e.g. BusinessPracticeSystem.Features.Home.CollectionHome.CollectionHomeForm. Do not make a root-namespace regex guess.

The runtime validator and harness must consume those fields, keeping legacy modes unchanged and reporting not-applicable modes explicitly. Practice profile runs resource loading, explicit starting-form construction, new database configuration and schema fixture checks, and real workflow checks. A future domain check cannot be skipped and called accepted simply because a profile lacks an implementation.

Update architecture/workflow-ownership.json for every added host, action, screen, resource and shared capability using its existing structure. Add an audit coverage assertion that every application project registered for build is present in ownership inventory and every action service under a registered project is inventoried. Exclude the existing compatibility helper and tooling projects via a small explicit allowlist with reasons. Inventory-backed architecture success must not omit newly added code. Rebuild MigrationValidationSystem after changing the embedded ownership JSON.

## Planned startup parameters for new hosts

- No arguments: open category home and let the user select title and practice workspace; do not create/reset data silently.
- `--title <id> --workspace <name>`: open a registered category title in that workspace. Reject foreign IDs, duplicate switches and invalid workspace names with a clear message and nonzero exit for invalid startup.
- `--create-practice --workspace <name> --fixture-version 1`: create only a new marked practice workspace and seed deterministic fixtures for that host; never overwrite existing data. Return a summary and exit. Reset remains an interactive confirmed workflow.
- For BusinessPracticeSystem, IDs are 1–20. Default base path is LocalAppData/WindowsFormsPractice/BusinessPracticeSystem; test automation may set WINDOWS_FORMS_PRACTICE_ROOT to an existing test-owned artifacts/practice directory. Validate the resolved workspace is within the configured base using normalized absolute paths and reject reparse-point escape before reset. Documentation shows explicit test paths.

Keep argument parsing and navigation in the entry point, fixture/schema mutation in owning services. These parameters are new-host interfaces only; existing application startup behavior is unchanged.

## Planned collection checker

Implement `python tooling/validate_collection.py --check` to validate exact IDs/titles/categories, status/evidence requirements, paths when implemented, readable-index drift, explicit host mappings, and build/ownership inventory coverage. `--write-index` regenerates only collection/README.md. Missing Planned files are allowed; missing claimed implemented files are errors. The checker validates metadata and evidence presence, not the truth of runtime acceptance.
