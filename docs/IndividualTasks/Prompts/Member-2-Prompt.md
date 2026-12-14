# Implementation Prompt — Member 2 (Add Contact: Validation & Duplicate Policy)

Copy everything below the line into your coding agent or use it as your own checklist.

---

You are contributing to a university F# project: a Contact Management System
(Add / Search by name / Search by phone / Edit / Delete contacts) built with
F#, .NET 10 and Windows Forms.

## Repository & branch

- Repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Base: `main` (if the core PR is merged) or `feature/core-contact-management`
- Create branch: `feature/member2-add-contact`

## Your assignment (full spec: `docs/IndividualTasks/Member-2.md`)

Improve add-contact validation and duplicate handling:

1. `src/Domain/Contact.fs` — extend `ContactValidation`:
   - `isValidName`: max 100 chars, reject control characters.
   - `isValidPhone`: reject letters; keep 7–15 digit rule.
   - `isValidEmail`: max 254 chars, reject consecutive dots / bad domains.
   - Add `normalizeEmail` (trim + lowercase).
2. `src/Application/ContactOperations.fs` — in `tryAddContact` only: store the
   normalized email; add `ContactError` cases if needed (`NameTooLong`,
   `InvalidCharacters`); extract duplicate detection into public
   `isDuplicateContact store name phone excludeId`.
3. `src/App/MainForm.fs` — only add new arms to `describeError`.
4. Create `tests/Member2Tests.fs` and add it to `tests/Tests.fsproj`
   (`<Compile Include="Member2Tests.fs" />` after the existing files).

## Rules

- Do NOT modify `searchByName`, `searchByPhone`, `tryUpdateContact`,
  `tryDeleteContact` logic, `Program.fs`, or `ContactRepository.fs`.
- All new logic must be pure F# (immutable, `Result`/`Option`).
- Build: `dotnet build ContactManager.slnx` → 0 errors.
- Test: `dotnet test ContactManager.slnx` → all pass. If Smart App Control
  blocks test DLLs (error 0x800711C7), verify logic via
  `dotnet fsi` script instead and note it in the PR.

## Commit & push (use YOUR OWN GitHub account)

```bash
git config user.name "Your Name"
git config user.email "you@github.com"   # the email on YOUR GitHub account
git checkout -b feature/member2-add-contact
git add -A
git commit -m "feat(domain): stricter name/phone/email validation rules"
git push -u origin feature/member2-add-contact
```

## Pull Request

Open a PR on GitHub: base `main` ← head `feature/member2-add-contact`.
Title: `Member 2: Add-contact validation & duplicate policy`.
Description: what changed, tests added, build/test results.
