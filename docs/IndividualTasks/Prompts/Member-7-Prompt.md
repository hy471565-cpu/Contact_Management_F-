# Implementation Prompt — Member 7 (GUI Polish & Integration Verification)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member7-gui-polish`

## Your assignment (full spec: `docs/IndividualTasks/Member-7.md`)

1. `src/App/MainForm.fs` — keyboard shortcuts (Enter=add/save, Delete=delete,
   F5=show all via `ProcessCmdKey` or `KeyDown`), empty-state label, double-click
   row fills fields, minor layout polish.
2. Create `scripts/verify.fsx` — F# Interactive smoke test that `#load`s the
   Domain/Application/Infrastructure sources and asserts all five operations +
   persistence; exit non-zero on failure. Must run via `dotnet fsi scripts/verify.fsx`.
3. Update `README.md` test section to mention `verify.fsx`.

## Rules

- Do NOT change business logic in `ContactOperations.fs`, `Domain`, or
  `Infrastructure`. Report bugs in the PR instead of fixing silently.
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Verify: `dotnet fsi scripts/verify.fsx` → ALL CHECKS PASSED.
- `dotnet test` must still pass (or note Smart App Control blockage in PR).

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"
git checkout -b feature/member7-gui-polish
git add -A
git commit -m "feat(ui): keyboard shortcuts, empty state, row double-click"
git push -u origin feature/member7-gui-polish
```

## Pull Request

Open a PR: base `main` ← head `feature/member7-gui-polish`.
Title: `Member 7: GUI polish & fsi verification script`.
