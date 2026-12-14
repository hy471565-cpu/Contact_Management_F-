# Member 6 — Delete Contact: Batch Delete & Audit Log

**Branch:** `feature/member6-delete-contact`
**Official requirement:** D. Delete contacts.

## Objectives

Extend deletion functionality while keeping `tryDeleteContact` intact:

1. In `src/Application/ContactOperations.fs` add:

   ```fsharp
   /// Delete several contacts at once. Returns (newStore, deletedIds, missingIds).
   let tryDeleteContacts (store: ContactStore) (ids: ContactId list)
       : ContactStore * ContactId list * ContactId list
   ```

   Pure function: removes all existing ids, reports which were missing.

2. Audit log in `src/Infrastructure/` — new file `AuditLog.fs` (register in
   `Infrastructure.fsproj`): append-only JSON-lines log at
   `%LocalAppData%\ContactManager\audit.log` recording
   `{ timestamp, action = "delete"|"delete-many", contactId, contactName }`.
   Provide `logDelete`/`logDeletes` functions. The App calls them after a
   successful delete — wire this in `MainForm.fs` `deleteContact` ONLY (small,
   contained change; Member 5 owns other parts of the form).

3. Keep single-delete confirmation dialog as-is.

## Files

- Modify: `src/Application/ContactOperations.fs` (add new function at end)
- Create: `src/Infrastructure/AuditLog.fs`; modify `src/Infrastructure/Infrastructure.fsproj`
- Modify: `src/App/MainForm.fs` (only inside `deleteContact` — add audit call)
- Create: `tests/Member6Tests.fs` + register in `tests/Tests.fsproj`

## Do NOT modify

- `tryDeleteContact` signature/behavior, `tryAddContact`, search functions,
  `tryUpdateContact`.
- `ContactRepository.fs` (audit log is a separate file).

## Tests required

- `tryDeleteContacts` removes multiple, reports missing ids, is immutable.
- `AuditLog` writes parseable lines to a temp path (accept a path parameter;
  do not hardcode only the default).
- Existing delete tests still pass.

## Acceptance criteria

- Build 0 errors; all tests pass.
- Deleting a contact in the UI produces an audit line.

## Suggested commits

- `feat(application): batch delete contacts`
- `feat(infrastructure): JSON-lines audit log for deletions`
- `feat(ui): audit deletes from main form`
- `test: batch delete and audit log tests`
