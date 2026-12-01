# Research: Practice Collection Implementation

**Date**: 2026-12-01 | **Scope**: repository evidence and design decisions, not application acceptance.

## 1. Current implementation baseline

**Decision**: Continue the existing BusinessPracticeSystem for M1 and retain all 14 current application projects. Use collection/applications.json for live status and the original capability matrix for immutable title identity and acceptance scope.

**Rationale**: WindowsFormsSystem.slnx and architecture/workflow-ownership.json contain 14 applications. BusinessPracticeSystem already has complete workflow owners for SupermarketCheckout, HardwareBilling, BookstoreSales, and StationeryStock plus workspace and catalog support. The collection has 96 Planned and 4 In progress entries (IDs 1, 10, 12, 14), with zero Accepted. Existing schema tables for a planned title do not establish implemented behavior. Title 1 has an evidence file but its metadata evidencePaths is empty; reconcile during acceptance review rather than promoting it now.

**Alternatives considered**: Restarting M1 would duplicate delivered work. Treating the old matrix's Planned column as current status would hide existing work. Importing old tasks without review would retain stale architecture assumptions.

## 2. Storage and package ownership

**Decision**: Use the existing shared/TursoDatabase/TursoDatabase.csproj for database-backed applications. Keep the Business Practice embedded provider, per-workspace files, Dapper operations and five embedded SQL resources. New database-backed category hosts use their own local embedded Turso adapters and disposable sample stores. Do not change an existing application's provider, schema, configuration, or data during workflow refactoring.

**Rationale**: The current library pins Dapper 2.1.89 and Turso.Data.Sqlite.Provider 0.8.3. BusinessPracticeSystem references this library plus Microsoft.Extensions.DependencyInjection 10.0.15 and PDFsharp-GDI 6.2.0. These are observed repository pins, not recommendations to upgrade. Shared library contracts assign connection/transaction disposal to callers and configuration to application adapters. No EF Core is needed.

**Alternatives considered**: Direct provider packages per app duplicate infrastructure. A collection-wide database violates application isolation. Returning to Microsoft.Data.Sqlite from the historical plan would reverse the current provider choice.

## 3. Governing architecture and stale summaries

**Decision**: Apply the current referenced global rules when they explicitly supersede older flat-layout and registration guidance. Preserve established public names and namespaces. Put new main workflows in action folders under their feature owner and supporting tasks in that action's Tasks directory; centralize feature registrations in the owning FeatureManager.AddFeatures. Existing Add<Action>Feature extensions retain mappings/order/lifetimes while being consolidated in a focused implementation task. Update the ownership inventory and its validator in the same change when teaching them the new structure.

**Rationale**: Repository rules apply global rules in full. The global action-folder and centralized-registration sections explicitly take precedence over older guidance. The constitution and current inventory still describe flat services and per-action registration. This plan records that drift rather than claiming the current code already follows the newer structure. Update the constitution summary during the prerequisite alignment task, without weakening governing rules or silently suppressing checks.

**Alternatives considered**: Creating both flat and nested services or two registration paths would duplicate ownership. Broadly reorganizing every existing application before delivering a title adds unnecessary risk; align touched workflows and track outstanding legacy structure explicitly.

## 4. Work sharing and phased scope

**Decision**: Keep seven ordered milestones and the catalog's planned host/workflow identities. Use current source evidence for reuse decisions; candidate code can supply domain examples but never substitutes for each title's own complete scenario. Complete M1 before M2 delivery. Later milestones receive explicit domain design and dependency reviews before their task groups, as specified in collection-roadmap.md.

**Rationale**: All 100 titles have matrix fixtures, expected outputs, plannedHost, workflow, and entryAction. A category shell is navigation; each complete menu workflow owns validation, persistence, outcomes and tests. Existing Shared/Catalog, Shared/Stock, Shared/Money and Shared/Database have actual consumers and remain single capability owners.

**Alternatives considered**: One executable per title is unnecessary. One generic CRUD feature for all titles would omit required behavior. Installing speculative media/security dependencies now would add unused packages; use built-in platform facilities first and verify any required new package at its category entry gate.

## 5. Reliability and external boundaries

**Decision**: Retain scoped operation IDs and request fingerprints for replay-safe commits, immutable receipt snapshots, integer-scaled persisted quantities/money and explicit conflict outcomes. Keep real local file import/export, PDF generation, two-workspace exchange, and restore checks. External business services use labelled fixtures; utilities must execute actual local operations.

**Rationale**: OperationLedger and schema constraints already support retry/rollback behavior. TursoDatabase README documents an existing backup-path apostrophe limitation: reject unsupported destinations before writing and keep the prior backup intact; do not imply a provider fix. Cancellation must propagate under current global rules; existing code that maps cancellation to expected failure needs a targeted behavior review while preserving documented boundary semantics.

**Alternatives considered**: Blind retries can double-post stock or payments. Last-write-wins catalog sync can discard concurrent edits. Mock-only local utility tests do not meet FR-009.

## Research closure

No unresolved design choices block task generation for the prerequisite work and M1. Later category entry designs are scheduled deliverables with explicit acceptance gates, not unspecified permission to start coding. No external package upgrade, hosted-service behavior, production certification, or fresh runtime pass is asserted by this research.

## Current evidence caveats

PracticeDefaults fixes the synthetic business date to 2026-11-23. Preserve it in fixtures. The initial M1 batch report is stale, and title 12/14 evidence describes the provider before shared Turso extraction; revalidate current behavior before acceptance. Current read-only checks pass for the collection (100 exact entries), architecture (14 applications, zero violations) and common Turso ownership (14 applications, zero violations). These checks do not measure runtime title acceptance.
