# Implementation Prompt — Member 6 (Delete Contact: Batch Delete & Audit Log)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member6-delete-contact`

## Your assignment (full spec: `docs/IndividualTasks/Member-6.md`)

1. `src/Application/ContactOperations.fs` — add `tryDeleteContacts store ids`
   returning `(newStore, deletedIds, missingIds)`; pure and immutable.
2. Create `src/Infrastructure/AuditLog.fs` — append-only JSON-lines audit log
   (`logDelete`, `logDeletes`, path parameter for tests); register in
   `Infrastructure.fsproj`.
3. `src/App/MainForm.fs` — inside `deleteContact` only, call the audit log
   after successful delete.
4. Create `tests/Member6Tests.fs` + register in `tests/Tests.fsproj`.

## Rules

- Do NOT change `tryDeleteContact`, add/search/update logic, `ContactRepository.fs`.
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Test: `dotnet test ContactManager.slnx` → all pass (or fsi verification if
  Smart App Control blocks test DLLs — note in PR).

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"
git checkout -b feature/member6-delete-contact
git add -A
git commit -m "feat(application): batch delete contacts"
git push -u origin feature/member6-delete-contact
```

## Pull Request

Open a PR: base `main` ← head `feature/member6-delete-contact`.
Title: `Member 6: Batch delete & audit logging`.
