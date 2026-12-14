# Implementation Prompt — Member 5 (Edit Contact: Dedicated Edit Mode)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member5-edit-contact`

## Your assignment (full spec: `docs/IndividualTasks/Member-5.md`)

Rework edit UX in `src/App/MainForm.fs`:

1. Add `isEditing` state + visible editing indicator.
2. Edit button → populate fields, enter edit mode, Add button becomes Save,
   show Cancel.
3. Save → `ContactOperations.tryUpdateContact` with selected id → persist,
   refresh, exit edit mode.
4. Cancel → restore fields / exit edit mode.
5. Extract any decision logic into a small pure helper and test it.
6. Create `tests/Member5Tests.fs` (or new `src/Application/EditState.fs` + tests)
   and register new files in the relevant `.fsproj`.

## Rules

- Do NOT change business logic in `ContactOperations` (add/search/delete) or
  `Domain`/`Infrastructure`. UI orchestration only.
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Test: `dotnet test ContactManager.slnx` → all pass (or fsi verification if
  Smart App Control blocks test DLLs — note in PR).

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"
git checkout -b feature/member5-edit-contact
git add -A
git commit -m "feat(ui): dedicated edit mode with save/cancel in main form"
git push -u origin feature/member5-edit-contact
```

## Pull Request

Open a PR: base `main` ← head `feature/member5-edit-contact`.
Title: `Member 5: Edit-contact mode in WinForms UI`.
