# Feature Specification: 100 Windows Forms Practice Applications

**Feature Branch**: `main` (existing branch; no branch created)

**Created**: 2026-12-01

**Status**: Ready for planning

**Input**: The user's 100 numbered Windows Forms titles in seven categories; spec init request. Practice-ready scope, reuse, and category-order delivery are carried forward as explicit planning assumptions from the existing collection specification.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Choose and run a practice application (Priority: P1)

As a learner, I can find a supplied title in its original category, locate its application and instructions, prepare sample data, and complete its core task.

**Why this priority**: A runnable, demonstrable application is the unit of value in this collection.

**Independent Test**: Follow one title's instructions from a fresh checkout with documented prerequisites installed, then perform its matrix scenario without undocumented setup.

**Acceptance Scenarios**:

1. **Given** the collection index, **When** I look up any original number or exact title, **Then** I find its category, implementation location, delivery status, and run instructions.
2. **Given** a delivered application and its sample scenario, **When** I follow its instructions, **Then** I complete the listed workflows and observe the expected outputs.
3. **Given** a missing prerequisite, **When** I follow the setup instructions, **Then** I can identify the dependency and how to install or configure it before launching the affected feature.

### User Story 2 - Complete a reliable practice workflow (Priority: P1)

As a learner acting in the role listed for a title, I can complete the specified workflow, correct invalid input, and understand failures without losing previously saved work.

**Why this priority**: Working outcomes teach more than disconnected screens or placeholders.

**Independent Test**: Execute a title's positive scenario, invalid-input case, and dependency-failure case against disposable sample data.

**Acceptance Scenarios**:

1. **Given** valid sample inputs, **When** I finish a workflow, **Then** I receive the matrix output and a clear completion message or game outcome.
2. **Given** missing required fields or an invalid range, **When** I submit, **Then** I receive an actionable message and no invalid record is saved.
3. **Given** an unavailable save location or required service, **When** an operation fails, **Then** I see a failure message, existing saved data remains intact, and retry does not duplicate the transaction.
4. **Given** a saved record in a persistent application, **When** I close and reopen it, **Then** the record and its committed relationships remain available.

### User Story 3 - Build on existing applications (Priority: P2)

As a maintainer, I can see which current application provides a starting point and which capabilities still need delivery for each title.

**Why this priority**: Reuse preserves the investment in the existing applications while making missing behavior visible.

**Independent Test**: Trace each mapped title to the recorded ownership evidence and compare its gaps with the title's acceptance scenario.

**Acceptance Scenarios**:

1. **Given** a mapped application, **When** I inspect the reuse register, **Then** I find the existing workflows, evidence location, and unverified or missing capabilities.
2. **Given** two titles mapped to one application, **When** one title passes its scenario, **Then** the other remains incomplete until its own acceptance criteria pass.
3. **Given** an existing form and saved dataset, **When** an extension is delivered, **Then** previously supported workflows, layouts, resource identities, and stored records continue to work.

### User Story 4 - Review category milestones (Priority: P2)

As a maintainer, I can review progress by category and distinguish planned, in-progress, blocked, and accepted titles.

**Why this priority**: Category delivery makes a large collection reviewable without claiming unfinished applications are complete.

**Independent Test**: Review one milestone's title counts and evidence without depending on later milestones.

**Acceptance Scenarios**:

1. **Given** the seven milestones, **When** I review their contents, **Then** they contain exactly the supplied ranges and no omitted or duplicated title.
2. **Given** a title with a known gap or failed acceptance check, **When** progress is reported, **Then** it is not marked accepted and the remaining work is visible.

### Edge Cases

- Empty searches or datasets show a usable empty state; unknown identifiers do not select another record.
- Duplicate identifiers and conflicting reservations are rejected without changing the original record or booking.
- Insufficient stock, funds, or capacity prevents completion and explains the correction required.
- Cancelled destructive actions leave data unchanged; failures during related writes leave no partial transaction.
- Invalid dates, reversed date ranges, zero divisors, negative quantities, and unsupported file formats receive actionable feedback.
- Missing devices, disconnected peers, locked files, and inaccessible save locations do not produce a success message.
- External simulations are visibly labelled at the point of use and cannot be mistaken for live confirmation.
- Resetting sample data requires confirmation and affects only the designated practice dataset.
- Games handle repeated restart, rapid input, completed boards, and terminal outcomes without continuing to score after the game ends.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The collection MUST preserve the exact 100 numbered titles and seven category names in [the capability matrix](../001-winforms-app-collection/capability-matrix.md), which is a normative part of this specification.
- **FR-002**: The collection MUST provide a readable index mapping every number and exact title to its application location, run instructions, category, and status. Text search in that index is sufficient; a separate catalog application is not required.
- **FR-003**: Each title MUST deliver all core workflows and outputs stated in its matrix row. A screen, stub, or launch-only demonstration does not satisfy this requirement.
- **FR-004**: Each title MUST include the sample fixture described by its matrix row, a repeatable walkthrough with expected results, and documented setup and launch steps. Fixtures MUST use synthetic data and require no paid account or live customer data.
- **FR-005**: Persistent applications MUST retain committed records across restarts. Users MUST receive actionable validation and failure messages, and failed multi-record operations MUST leave no partial transaction or duplicate completion on retry.
- **FR-006**: Each title MUST have evidence for its positive matrix scenario, at least one relevant invalid-input or illegal-action scenario, and an applicable failure scenario. Games MUST demonstrate start, play, win/loss/draw where applicable, and restart. Tools MUST demonstrate their output and the handling of unavailable resources.
- **FR-007**: Reuse MUST follow [the reuse register](../001-winforms-app-collection/reuse-register.md). Existing names and behavior MUST be preserved. No title may be accepted solely because an existing application has a similar name or a passing architecture check.
- **FR-008**: Shared implementations MAY satisfy multiple titles only when each title has its own discoverable entry workflow, documentation, sample scenario, and acceptance evidence. All original applications MUST remain available; an unmapped application need not be forced into a title.
- **FR-009**: Real integrations MUST be used for local capabilities intrinsic to a tool, such as file operations, media playback, encryption, and backup of a disposable database. External business services and optional specialist hardware MAY use labelled simulations as stated in the matrix.
- **FR-010**: Each application using a simulation MUST identify simulated inputs, outputs, and limitations in its instructions and screen. Simulated payment, travel booking, insurance processing, and exchange-rate results MUST NOT claim live execution.
- **FR-011**: Each title MUST have a maintained status of Planned, In progress, Blocked, or Accepted. A Blocked status MUST state the unmet dependency. Accepted requires all FR-003 through FR-010 evidence applicable to that title and the repository's governing checks.
- **FR-012**: Delivery MUST follow the seven category milestones below, in order. Reuse discovery and shared prerequisite preparation may happen earlier; a later category cannot substitute for missing titles in the current category.
- **FR-013**: Instructions MUST explain how to create or restore disposable sample data without overwriting personal files or an existing non-practice database. Existing application prerequisites MUST remain documented.
- **FR-014**: Scheduling applications MUST reject overlapping use of the same exclusive resource. Financial and stock applications MUST show quantities, rates, currency or units, and calculation inputs so walkthrough results can be independently checked.
- **FR-015**: Healthcare and finance scenarios MUST use fictional records and explicitly state their educational scope. Prescription and vaccination tools record supplied plans rather than recommending clinical treatment; banking and insurance tools use simulated accounts and claims.

### Key Entities *(include if feature involves data)*

- **Practice title**: Original number, exact title, category, role, core capabilities, sample fixture, outputs, dependency mode, and acceptance scenario.
- **Application mapping**: Existing or planned application location, reuse classification, evidence, outstanding gaps, and titles served.
- **Delivery milestone**: Ordered category, title range, expected count, and acceptance progress.
- **Acceptance evidence**: Title number, scenario, inputs, expected and observed results, environment, date, and remaining limitations.
- **Practice dataset**: Fictional records or disposable files with setup, reset, and recovery instructions owned by the application.

### Delivery Milestones

| Milestone | Category | Titles | Count | Exit condition |
| --- | --- | --- | --- | --- |
| M1 | Business, POS & Inventory Systems | 1–20 | 20 | All 20 titles accepted |
| M2 | Education & Academic Management | 21–35 | 15 | All 15 titles accepted |
| M3 | Healthcare & Clinic Systems | 36–45 | 10 | All 10 titles accepted |
| M4 | Hospitality, Travel & Real Estate | 46–60 | 15 | All 15 titles accepted |
| M5 | HR, Finance & Office Tools | 61–75 | 15 | All 15 titles accepted |
| M6 | Desktop Utilities & Developer Tools | 76–90 | 15 | All 15 titles accepted |
| M7 | 2D Arcade & Logic Games | 91–100 | 10 | All 10 titles accepted |

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The index and matrix contain exactly 100 unique IDs covering 1–100, with category counts of 20, 15, 10, 15, 15, 15, and 10; all supplied titles are preserved verbatim.
- **SC-002**: For every accepted title, a reviewer can follow its instructions from documented prerequisites to the stated sample outcome without undocumented setup; all listed core workflows have passing evidence.
- **SC-003**: All 100 titles pass their positive scenario and applicable validation and failure checks before the collection is called complete.
- **SC-004**: Every persistent application passes save-close-reopen verification, and every game passes restart and terminal-outcome verification.
- **SC-005**: Every reuse mapping has traceable evidence and explicit gaps; zero titles are accepted with unresolved core-capability gaps.
- **SC-006**: All seven milestones report exact accepted/total counts and disclose blocked work; every accepted title includes run instructions, sample setup, and integration limitations.

## Assumptions

- Audience: learners practising desktop development and maintainers expanding this repository; the deliverable is an educational collection, not certified production software.
- The original seven categories and 100 titles are the product boundary. A distinct executable per title is not required when FR-008 is satisfied.
- This specification task produces documentation and spec-kit setup only. Application delivery, detailed technical choices, and task breakdown follow in later planning.
- Existing database technologies and schemas remain unchanged. New application storage and technical interfaces will be decided during implementation planning under the governing rules.
- Single-user local practice is the default except titles explicitly involving multiple branches, LAN peers, or concurrent booking conflicts. Those titles require the matrix's multi-party scenario.
- Currency exchange uses dated sample rates; tax, payroll, dosage, insurance, and gold-rate inputs are explicitly supplied practice values rather than jurisdictional or clinical advice.
- External booking, carrier, payment, insurance, and routing services use labelled fixtures. Local file, device, media, networking, and backup tools must actually perform their stated local function; exceptions are explicit in the matrix.
- Synthetic samples and disposable output directories are provided with each accepted title. Hardware simulations accept manual barcode/RFID input; genuine decoding is required for the dedicated generator/reader title.
- Repository [rules.md](../../rules.md) and its referenced global rules govern architecture, names, preserved assets, workflow ownership, providers, formatting, verification, and task commits. Technical constraints are recorded in the constitution rather than embedded in user-facing requirements.
- The specification and matrix are ready for implementation planning, not evidence that any title is already accepted.

## Initialization Scope

- This initialization creates one collection specification covering all supplied titles; it does not create 100 separate features or implement applications.
- The existing capability matrix remains the authoritative title and scenario catalog. Its Planned statuses are specification baselines, not a current delivery audit.
- The referenced reuse register records earlier discovery. Implementation planning must recheck current application ownership, count, and gaps before relying on that evidence.
- Existing plans and tasks remain historical inputs and are not automatically adopted as the plan for this feature. A new planning pass must apply the current repository rules, including the shared database service requirements.
- Source-code discovery on external sites is outside this initialization; the supplied titles are the search vocabulary and no external source availability is asserted.
