# Windows Forms Collection Constitution

## Core Principles

### I. Preserve existing applications

Retain the existing 13 applications, their agreed System names, form CLR namespaces, designer bindings, resource identities, layouts, reports, assets, providers, schemas, and business behavior. New capabilities must not silently alter existing workflows. Extend the collection through explicit, reviewable work.

### II. Own complete menu workflows

Follow repository rules.md and its referenced global rules. Each complete menu workflow owns its entry screens, action services, immutable request/response contracts, validation, persistence, and success/failure handling. Keep independent workflows separate even when hosted in one shell. Shared capabilities have one explicit owner.

### III. Keep presentation and business work separate

WinForms entry points own presentation, binding, confirmation, and navigation. Constructor-injected feature services own business validation and database operations and return Shared.Result<TResponse> with supplied statuses and messages. Preserve exact agreed action identifiers, including public method names without an added Async suffix. Register feature services centrally in `FeatureManager.AddFeatures(this IServiceCollection services)` (replacing earlier per-module `Add<ActionName>Feature` registration files) and preserve lifetimes/order; no reflection-based dispatch, MediatR, or Scrutor.

### IV. Preserve database boundaries

Keep connection configuration outside feature services, pass cancellation through asynchronous I/O, and transact related writes. All Windows Forms applications that need database access reference `shared/TursoDatabase/TursoDatabase.csproj` and use its `TursoDb` methods for provider connection creation and common database commands rather than duplicating infrastructure. Preserve existing providers and schemas unless explicitly authorized otherwise. If EF Core is introduced, use Database First scaffolding into a separate <App>.Database project under the exact commands and constraints in rules.md; no Code First migrations or hardcoded OnConfiguring strings.

### V. Verify honestly

Keep applications on .NET 10 Windows Forms and .slnx solutions. Maintain zero warnings without concealment through suppressions. Record remaining migration and title-delivery work explicitly. Architecture checks, fixture tests, simulations, and live end-to-end validation must be reported according to their actual coverage.

## Engineering Constraints

- Organize feature operations in action folders under the owning feature: `Features/<Group>/<Workflow>/<Action>/`, with main orchestration directly in `<Action>/` and supporting task files in `<Action>/Tasks/` (replacing the earlier flat-folder restriction). Put contracts in `<Workflow>Models.cs` and preserve partial entry points beside owning services.
- Place natural-receiver reusable helpers in the owning Shared/DevCode.cs using namespace Shared and public static class DevCode. Keep workflow policy with its workflow.
- Apply global C# regions, whitespace, declarations, initializers, awaited-result and control-flow conventions and the repository .editorconfig.
- The exact commands and rules in repository rules.md and C:/Users/Sann Lynn Htun/.codex/rules.md remain authoritative; this document summarizes them rather than replacing them.

## Delivery and Quality Gates

Specification readiness does not mean applications are implemented. Follow the collection matrix and per-title acceptance evidence. Build affected applications and run appropriate behavior checks. Repository-wide application changes require Debug and Release builds of WindowsFormsSystem.slnx and runtime validation, plus the architecture and formatting checks required by rules.md. Documentation-only work uses document, inventory and spec-kit resolution checks without claiming new runtime validation.

Use exact requested branch names, without automatically adding codex/. Use a separate Conventional Commit per task and stage only task changes.

## Governance

This constitution records already established repository/global rules for spec-kit use. It introduces no permission to change schemas, providers, routes, or unrelated workflows. User instructions and the authoritative rules govern conflicts. Update this summary when those rules change and assess affected specifications.

**Version**: 1.1.0 | **Ratified**: 2026-11-23 | **Last Amended**: 2026-12-02

### Amendment Impact (1.1.0)
- Adopted authoritative global action-folder/`Tasks/` workflow structure and centralized `FeatureManager.AddFeatures` registration precedence over historical flat-folder and per-module registration rules.
- Recorded shared `TursoDatabase` (`TursoDb`) ownership for all database-backed WinForms applications.
- No verification or quality gates were waived.
