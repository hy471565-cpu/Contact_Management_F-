# Implementation Prompt — Member 4 (Phone Number: Normalization & Search)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member4-phone-search`

## Your assignment (full spec: `docs/IndividualTasks/Member-4.md`)

1. Create `src/Domain/PhoneNumber.fs` — `PhoneNumber` record `{ Raw; Digits }`
   with `tryCreate`, `normalize`, `isValid`, `formatDisplay`. Register it in
   `Domain.fsproj` AFTER `Contact.fs`.
2. In `src/Application/ContactOperations.fs`: add `searchByPhonePartial`
   (substring on normalized digits); keep `searchByPhone` exact behavior.
3. Do NOT change the `Contact` record or other operations.
4. Create `tests/Member4Tests.fs` + register in `tests/Tests.fsproj`.

## Rules

- Do NOT modify `searchByName`, add/update/delete, `MainForm.fs`, `Infrastructure`.
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Test: `dotnet test ContactManager.slnx` → all pass (or fsi verification if
  Smart App Control blocks test DLLs — note in PR).

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"
git checkout -b feature/member4-phone-search
git add -A
git commit -m "feat(domain): PhoneNumber type with normalization and formatting"
git push -u origin feature/member4-phone-search
```

## Pull Request

Open a PR: base `main` ← head `feature/member4-phone-search`.
Title: `Member 4: Phone normalization & partial phone search`.
