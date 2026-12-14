# Team Contributions — 7 Members

Repository: https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy

The university requires at least 4 members to contribute via GitHub operations;
the goal is genuine contributions from all 7. **Each member commits and pushes
using their own GitHub account.** Nobody should commit on another member's behalf.

## Responsibility table

| Member | Owns | Branch | Key files |
|---|---|---|---|
| 1 (owner) | Architecture, domain model, core ops, WinForms UI, persistence, initial tests, docs | `feature/core-contact-management` (merged to `main`) | all of `src/` baseline, `tests/` baseline |
| 2 | Add-contact validation & duplicate-policy improvements | `feature/member2-add-contact` | `src/Domain/Contact.fs`, `src/Application/ContactOperations.fs`, `tests/Member2Tests.fs` |
| 3 | Name search: ranking/scoring + matching tests | `feature/member3-name-search` | `src/Application/ContactOperations.fs` (`searchByName`/new fns), `tests/Member3Tests.fs` |
| 4 | Phone normalization type + phone search improvements | `feature/member4-phone-search` | `src/Domain/Contact.fs` or new `PhoneNumber.fs`, `src/Application/ContactOperations.fs`, `tests/Member4Tests.fs` |
| 5 | Edit-contact UX: dedicated edit mode + tests | `feature/member5-edit-contact` | `src/App/MainForm.fs`, `tests/Member5Tests.fs` |
| 6 | Delete-contact: batch delete + audit log | `feature/member6-delete-contact` | `src/Application/ContactOperations.fs`, `src/Infrastructure/`, `tests/Member6Tests.fs` |
| 7 | GUI polish, keyboard UX, integration/verification script | `feature/member7-gui-polish` | `src/App/MainForm.fs`, `scripts/verify.fsx`, docs |

## Dependency notes

- Members 3, 4 and 6 all touch `ContactOperations.fs` — they edit **different
  functions**, so conflicts are unlikely; whichever PR merges second may need a
  trivial rebase.
- Members 5 and 7 both touch `MainForm.fs` — different regions (edit handler vs.
  layout/keys); minor conflicts possible.
- Every member adds one new test file + one `<Compile Include>` line in
  `tests/Tests.fsproj` — expect a one-line conflict there; keep both lines.
- Recommended merge order: 2 → 4 → 3 → 6 → 5 → 7 (validation first, UI last).

## Deadlines

All pushes, PRs, reviews and merges must be recorded **at least 5 days before
the project discussion date** (exact date TBD by the instructor — check with
them). See `docs/GitWorkflow.md`.
