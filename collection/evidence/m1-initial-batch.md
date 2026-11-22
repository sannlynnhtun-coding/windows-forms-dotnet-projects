# M1 initial implementation batch

Validated 2026-11-23 on Windows x64 with .NET SDK 10.0.404. Tasks T001-T044 are complete; T045-T157 remain unchecked. This records an implementation checkpoint, not full M1 acceptance. The requested T001-T037 title 1 MVP is complete, with native checkout/history review in [title 1 evidence](01.md). Shared party maintenance and title 10 hardware billing were implemented next; hardware service walkthrough and native-review limits are in [title 10 evidence](10.md).

## Current verification

- WindowsFormsSystem.slnx Debug and Release: zero warnings/errors.
- MigrationValidationSystem Release: zero warnings/errors.
- Runtime validation: all 14 applications passed; logs are under migration-logs. Existing live-server/ACE limitations remain, so this does not certify those providers end to end.
- New host: 76 actual-provider behavior assertions across Foundation (27), Startup (11), SupermarketCheckout (21), Party (9), HardwareBilling (8).
- Tooling regressions: 16 tests passed. Architecture audit: 14 applications, zero violations; new host has six complete workflow owners and 14 actions.
- Collection validator: 100 exact titles and valid metadata. Titles 1 and 10 remain In progress; no title is prematurely marked Accepted.
- Formatting: native whitespace formatters ran for the combined solution and both tooling projects. Global formatter checked 1,718 files with zero remaining formatting requirements. A formatter/native-whitespace disagreement in one test expression was removed by using a named request and result; the assertions retain their original behavior.
- Preservation: git diff against baseline cdb06bc9ba9beb338187dae09a09abde1533c2b5 found no source differences in any of the original 13 application directories. Of 248 captured baseline files, 245 hashes remain identical; the three intentional integration changes are architecture/workflow-ownership.json, migration-projects.json and the validation harness project reference.

All completed numbered tasks have separate Conventional Commits and corresponding tasks.md updates. This checkpoint's formatting and verification records are a separate maintenance commit. No .specify/extensions.yml exists, so no before/after implementation hooks apply.

## Remaining work

Bookstore (T045) is the next implementation task. The remaining M1 workflows, whole-milestone reliability/performance checks, dependency publication notices, independent rebuilds, native acceptance walkthroughs and final acceptance reporting remain to be completed. Titles 21-100 remain Planned. Existing practice workspaces are not silently reseeded; use a new workspace name to obtain newly added title fixtures.
