# Member 5 — Edit Contact

## Assigned feature
Update an existing contact's details immutably, with full re-validation and duplicate protection.

## Files you own (do not touch any other file)
- `src/Services/EditContact.fs`

Note: `src/Models/EditLogic.fs` (the `EditMode` UI state machine) is coordinator/shared — do not modify it; your module only performs the store update.

## Required functions & signatures

Module `EditContact` (namespace `ContactManager.Services`):

```fsharp
val tryUpdateContact :
    store: ContactStore -> id: ContactId -> name: string -> phone: string -> email: string
    -> OperationResult<ContactStore * Contact>
```

- `Error (ContactNotFound id)` when the id does not exist.
- Same validation as add (via `ContactOperations.validateFields`).
- Duplicate check EXCLUDES the contact being edited (`isDuplicateContact ... (Some id)`).
- On success returns `Ok (newStore, updatedContact)` — original store untouched; same `Id` preserved; email normalized.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `Contact`, `ContactId`, `ContactStore`, `ContactError`, `OperationResult`
- `ContactManager.Services.ContactValidation`: `normalizeEmail`
- `ContactManager.Services.ContactOperations`: `validateFields`, `isDuplicateContact`

## Expected behavior
- Editing to invalid data → same errors as Add (`EmptyName`, `NameTooLong`, `InvalidName`, `InvalidPhone`, `InvalidEmail`).
- Renaming to another contact's name+phone → `Error DuplicateContact`.
- Keeping your own name+phone → allowed (self is excluded from duplicate check).
- Immutability: the input store still contains the OLD contact after the call.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: successful update, not-found id, invalid field, duplicate exclusion of self, immutability of original store.

## Integration instructions
1. Submit `EditContact.fs` as-is.
2. Coordinator adds one `<Compile Include>` to `Services.fsproj`.
3. Coordinator wires Edit → Save/Cancel flow in `MainForm.fs` (loads fields, calls `tryUpdateContact`, persists via `ContactRepository`).
