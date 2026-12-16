# Member 4 — Edit, Delete & Edit State

## Files you own
- `src/Services/EditContact.fs` — `tryUpdateContact`
- `src/Services/DeleteContact.fs` — `tryDeleteContact`, `tryDeleteContacts`
- `src/Models/EditLogic.fs` — `EditMode` DU (`Browsing | Editing of ContactId`) + `beginEdit`/`endEdit`/`isEditing`/`targetId`/`shouldUpdate`

## Responsibilities
- Immutable contact update with full re-validation and self-excluding duplicate check.
- Single + batch immutable delete with missing-id reporting.
- Pure edit-mode state machine used by the UI.

## Signatures
```fsharp
tryUpdateContact : ContactStore -> ContactId -> string -> string -> string -> OperationResult<ContactStore * Contact>
tryDeleteContact : ContactStore -> ContactId -> OperationResult<ContactStore>
tryDeleteContacts : ContactStore -> ContactId list -> ContactStore * ContactId list * ContactId list
```

## Dependencies (read-only)
`ContactManager.Models` types + `ContactOperations.validateFields`/`isDuplicateContact` (Member 2's kernel — call, don't modify).

## Rules
- `EditLogic.fs` lives in Models but is YOUR file — it must stay dependency-free (only `ContactId`).
- Update preserves `Id`, normalizes email, never mutates input store.
- Batch delete returns `(newStore, deletedIds, missingIds)`.

## Testing
Suggest `check` lines for `verify.fsx`: update success/not-found/duplicate-self-exclusion/immutability, delete single/missing/batch, EditMode transitions.

## Integration
Submit files as-is; coordinator adds `EditLogic.fs` to `Models.fsproj` (after `ContactStore.fs`) and the two Services files to `Services.fsproj`.
