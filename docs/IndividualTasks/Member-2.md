# Member 2 — Add Contact: Validation & Duplicate Policy

**Branch:** `feature/member2-add-contact`
**Official requirement:** A. Add new contacts (name, phone, email).

## Objectives

Improve the robustness of contact creation without changing the public API shape:

1. Extend `ContactValidation` in `src/Domain/Contact.fs`:
   - `isValidName`: max length 100 chars; reject control characters.
   - `isValidPhone`: reject phones containing letters; keep 7–15 digit rule.
   - `isValidEmail`: add a max length (254) and reject consecutive dots / leading-dot domains.
   - Add `normalizeEmail` (trim + lowercase) for consistent storage.
2. In `src/Application/ContactOperations.fs` `tryAddContact`:
   - Store `Email` normalized via `normalizeEmail`.
   - Add a new `ContactError` case `NameTooLong` and `InvalidCharacters` if needed
     (update `describeError` in `MainForm.fs` accordingly — coordinate: only add
     the match arm, do not restructure the form).
3. Duplicate policy: keep "same normalized name AND phone" but extract it into a
   public function `isDuplicateContact store name phone excludeId` so it can be
   reused and unit-tested.

## Files

- Modify: `src/Domain/Contact.fs`
- Modify: `src/Application/ContactOperations.fs` (add/tryAddContact region only)
- Modify: `src/App/MainForm.fs` (only `describeError` match — add new arms)
- Create: `tests/Member2Tests.fs` and register it in `tests/Tests.fsproj`

## Do NOT modify

- `searchByName`, `searchByPhone`, `tryUpdateContact`, `tryDeleteContact` logic
  (other members own these).
- `Program.fs`, `ContactRepository.fs`.

## Tests required (`tests/Member2Tests.fs`)

- Name > 100 chars rejected.
- Phone with letters rejected.
- Email with consecutive dots rejected.
- Email stored lowercase/trimmed.
- `isDuplicateContact` returns true/false correctly, respects `excludeId`.

## Acceptance criteria

- `dotnet build ContactManager.slnx` → 0 errors.
- `dotnet test ContactManager.slnx` → all tests pass (new + existing).
- Adding a contact through the UI still works end-to-end.

## Suggested commits

- `feat(domain): stricter name/phone/email validation rules`
- `feat(application): normalize email and expose duplicate check`
- `test: add-contact validation and duplicate policy tests`
