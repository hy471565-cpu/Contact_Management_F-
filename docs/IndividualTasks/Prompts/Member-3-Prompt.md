# Implementation Prompt — Member 3 (Search by Name: Ranking & Matching)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member3-name-search`

## Your assignment (full spec: `docs/IndividualTasks/Member-3.md`)

Upgrade name search with ranking in `src/Application/ContactOperations.fs`:

1. Add `searchByNameRanked (store: ContactStore) (query: string) : (Contact * int) list`
   — score exact normalized match = 3, starts-with = 2, substring = 1;
   sort by score desc then name asc.
2. Keep `searchByName` signature/behavior compatible (may delegate to ranked).
3. Optional: `searchAll` across name/phone/email — new function only.
4. Create `tests/Member3Tests.fs` + register in `tests/Tests.fsproj`.

## Rules

- Do NOT change `searchByPhone`, add/update/delete logic, `Domain`, or `MainForm.fs`.
- Pure functions only; reuse `ContactValidation.normalizeName`.
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Test: `dotnet test ContactManager.slnx` → all pass (or fsi verification if
  Smart App Control blocks test DLLs — note in PR).

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"
git checkout -b feature/member3-name-search
git add -A
git commit -m "feat(application): ranked name search with match scoring"
git push -u origin feature/member3-name-search
```

## Pull Request

Open a PR: base `main` ← head `feature/member3-name-search`.
Title: `Member 3: Ranked name search`.
