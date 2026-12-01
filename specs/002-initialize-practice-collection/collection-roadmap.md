# Ordered Collection Delivery Roadmap

The original matrix fixes all 100 exact titles and scenarios. [workflow-ui.md](contracts/workflow-ui.md) adopts each current metadata host/workflow/entry name. This roadmap replaces stale historical scheduling assumptions; zero titles are Accepted at planning time.

## Prerequisites and first delivery

1. Align the constitution summary and inventory/validator with current global action-folder/Tasks and central feature registration precedence before restructuring touched workflows. Preserve names/resources and track untouched older layout explicitly. Audit success under the old inventory is not evidence of the newer layout.
2. Revalidate the four In progress titles (1, 10, 12, 14) on current shared Turso behavior. Keep fixtures' intentional business date 2026-11-23. Reconcile title 1 evidencePaths and stale pre-Turso/batch reports. Complete their matrix/negative/failure/persistence and performance checks before acceptance.
3. Complete M1 by the dependency groups below; each title remains an independent workflow and evidence unit. Shared prerequisites may be built early; M2 delivery begins only after M1 is fully accepted.

| M1 group | IDs | Shared prerequisites | Distinct required outcomes |
| --- | --- | --- | --- |
| Existing sales and stock | 1, 10, 12, 14 | Current catalog/stock/money/workspace and replay ledger | Existing receipts, measured units, book metadata/history, referenced movements/low stock; regressions and missing acceptance evidence |
| Catalog and stock specialization | 2, 5, 6, 7, 11, 15 | Scoped products, batches, serials, bins, compatibility | Reject expired batch; production/sales balance; unique device/IMEI; atomic bin transfer; vehicle-compatible part lookup |
| POS and order specialization | 3, 4, 8, 9, 13, 16 | Posting plus specialization above as applicable | Per-table orders; dated dashboard; tiered wholesale/order dispatch; variant sale/return; supplied weight/rate charges; repeated barcode scans |
| Procurement and fulfillment | 18, 17 | Supplier/customer capabilities, stock journal, operation replay | Partial goods receipt without over-receipt; real order import/reservation/pick/pack/dispatch |
| Documents and exchange | 19, 20 | Immutable receipts/documents and branch event persistence | Actual readable PDF; two-workspace replay/conflict/convergence; interrupted file handling |

Each group's full minimum scope is its matrix rows, including any workflow not abbreviated in this table. Create per-title diagrams, concrete action contracts, fixture inputs/expected arithmetic, tests and evidence tasks in the new tasks.md. Reuse the five current schema resources rather than reinitializing existing workspaces. A missing invariant must be explicitly designed before a new practice-schema change.

## Category sequence and design gates

| Milestone | IDs / count | Host and current reuse candidates | Required domain design before category task generation | Exit |
| --- | --- | --- | --- | --- |
| M1 Business, POS & Inventory Systems | 1–20 / 20 | Existing BusinessPracticeSystem; Cafe/Bakery/Inventory remain reference implementations | Current M1 model/contracts plus concrete task-level diagrams and gaps above | 20/20 Accepted |
| M2 Education & Academic Management | 21–35 / 15 | Proposed EducationPracticeSystem; verify Enrollment for 21/22, SchoolLibrary or LibraryManagement for 24 | Student/course/loan/fee/admission state; capacity/last-place concurrency; duplicate scan; supplied grading; dorm beds; transport fixtures; timetable overlap; scholarship, RSVP, citation and lab checkout fixtures | 15/15 Accepted, M1 closed |
| M3 Healthcare & Clinic Systems | 36–45 / 10 | Proposed HealthcarePracticeSystem; no proven existing full title | Fictional patient/animal identity, provider appointments, lab units, blood expiry, optical records, supplied prescriptions and vaccination plans, bed exclusivity and fixture claims | 10/10 Accepted, M2 closed |
| M4 Hospitality, Travel & Real Estate | 46–60 / 15 | Proposed HospitalityPracticeSystem; assess RealEstate and MemberManagement against full listing/lease/membership requirements | Resource/seat/interval identities, transactional conflict/cancellation/release, rates/deposits, fleet, lease, check-in, membership expiry, laundry and parcel transitions | 15/15 Accepted, M3 closed |
| M5 HR, Finance & Office Tools | 61–75 / 15 | Proposed OfficePracticeSystem; verify Payroll for 61 and HR/Leave for full shift/decision behavior | Supplied payroll, balanced journal, atomic fictional transfers, amortization rounding, shifts/leave, task/deal/ticket state, contacts/visitors, real archive, depreciation and reimbursement uniqueness | 15/15 Accepted, M4 closed |
| M6 Desktop Utilities & Developer Tools | 76–90 / 15 | Proposed DesktopUtilitiesSystem; existing backup helpers are infrastructure only | Real file/media/image/capture/device/clipboard operations; protected vault/authenticated encryption review; actual QR/barcode decode; two-instance LAN/hash; disposable restore; dated rates/timezones; platform/package license review | 15/15 Accepted, M5 closed |
| M7 2D Arcade & Logic Games | 91–100 / 10 | Proposed ArcadePracticeSystem; workflow-owned engines | Concrete rules, scoring and terminal states for each game; deterministic seed/time; legal/illegal moves; bounded fixed-step updates; local AI/tie-break policy and repeat restart fixtures | 10/10 Accepted, M6 closed |

Before generating any later category task group, extend this feature's data model/contracts/research with all concrete fields, state guards, per-title scenarios, dependency pins verified against primary documentation, and runnable commands. Until then only design/discovery work for that category is ready. This keeps the collection plan complete at the roadmap level without claiming later domains are already implementation-ready.

## Reuse and release decisions

Reuse passes only when current source and repeatable evidence cover the full matrix scenario and required failure/persistence behavior without changing an original schema or workflow. Choose one primary host per title. Where a required model cannot be represented, use the planned isolated category host for the complete affected workflow; do not dual-write, overload unrelated fields or inject another action service. Record the decision, source revision, gaps and affected title IDs in a current feature-local reuse report during implementation, linking the historical register.

Every release retains all original applications. Register new hosts in the solution, application/runtime registry, architecture inventory and shared Turso audit. No accepted title is demoted or silently redefined by another title's implementation. Final completion requires 100/100 Accepted in exact category counts and no unresolved required failures. No delivery date, production certification or external publication is promised by this plan.
