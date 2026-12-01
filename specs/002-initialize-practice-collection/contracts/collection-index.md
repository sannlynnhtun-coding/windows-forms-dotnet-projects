# Collection Index and Evidence Contract

**Version**: 1 | **Authority**: collection/applications.json; exact titles/categories from specs/001-winforms-app-collection/capability-matrix.md.

## Existing metadata interface

The top-level object contains schemaVersion = 1 and titles, ordered by id 1–100. Each row contains id, exactTitle, categoryId, milestone, plannedHost, implementedHost, workflow, entryAction, projectPath, instructionsPath, status, blockedReason, evidencePaths and reuseReference. Existing null values mean no delivered path/reference; they must not be rendered as a launch link. Paths are repository-relative and must resolve within the repository.

Statuses are exactly Planned, In progress, Blocked or Accepted. In progress/Accepted require an existing project and implementedHost. Accepted additionally requires an actual entry action, setup/walkthrough document, evidence files and a reviewer-confirmed complete matrix scenario plus applicable negative/failure/persistence tests. File existence is necessary but insufficient. Blocked requires a nonempty dependency reason. Keep a failed or skipped check visible; never label it passed.

collection/README.md is generated from metadata with tooling/validate_collection.py --write-index; --check rejects stale generated output. --find accepts an ID or case-insensitive title substring; unknown input yields no matches. Exact title identity and category counts cannot change. No separate catalog application is needed.

## Acceptance record content

Each collection/evidence/<id>.md records title, source revision, fixture version and fixed business date, environment/provider, scenario and concrete inputs, expected and observed outcomes, checks and their result, artifact paths, known limitations and reviewer/date. Include all matrix core workflows, invalid/illegal action, applicable resource failure, save/reopen or game restart, and retry/conflict cases. Runtime checks and simulated external interactions are labelled separately.

The existing evidence remains historical until revalidated against current source/provider. IDs 1/10/12/14 remain In progress at this planning baseline. Title 1 metadata lacks its existing evidence reference; reconcile this without claiming acceptance. IDs 12/14 have pre-Turso evidence, and the initial batch report is stale. Preserve prior records and append current results rather than rewriting history.

## Contract checks

- Compare every ID/title/category to the normative matrix and all seven expected counts.
- Reject unsupported versions, missing implemented paths, accepted titles without evidence, and Blocked without a reason.
- Verify generated index consistency, unknown search behavior, and one implemented route per live title.
- Reconcile per-title observed evidence with status before closing a milestone; never infer delivery from schema tables or navigation placeholders.
