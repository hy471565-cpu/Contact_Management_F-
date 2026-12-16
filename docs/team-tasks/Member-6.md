# Member 6 — Delete Contact

## Assigned feature
Delete contacts immutably — single and batch — with missing-contact handling.

## Files you own (do not touch any other file)
- `src/Services/DeleteContact.fs`

Note: the UI confirmation dialog (Yes/No `MessageBox`) lives in `MainForm.fs` — coordinator-owned. Your module only removes contacts from the store; document this flow in your submission notes.

## Required functions & signatures

Module `DeleteContact` (namespace `ContactManager.Services`):

```fsharp
val tryDeleteContact : store: ContactStore -> id: ContactId -> OperationResult<ContactStore>

val tryDeleteContacts :
    store: ContactStore -> ids: ContactId list
    -> ContactStore * ContactId list * ContactId list
```

- `tryDeleteContact`: `Ok newStore` (immutable `Map.remove`) or `Error (ContactNotFound id)`.
- `tryDeleteContacts`: returns `(newStore, deletedIds, missingIds)` — removes every id that exists, reports the rest as missing. Pure; original store unchanged.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `ContactId`, `ContactStore`, `ContactError`, `OperationResult`

## Expected behavior
- Deleting a non-existent id → `Error (ContactNotFound id)`, store unchanged.
- Batch delete of `[exists; missing]` → newStore without the existing one, `deletedIds=[exists]`, `missingIds=[missing]`.
- No exceptions for missing ids in batch mode.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: single delete, delete-missing error, batch delete partitioning, immutability.

## Integration instructions
1. Submit `DeleteContact.fs` as-is.
2. Coordinator adds one `<Compile Include>` to `Services.fsproj`.
3. Coordinator wires the Delete button + Del key in `MainForm.fs`: confirm dialog → `tryDeleteContact` → `ContactRepository.save` → grid refresh. (Clear Fields button is plain UI — no service call needed.)
