# Member 2 — Services Base (Validation, Kernel, Add, Show All)

## Files you own
- `src/Services/ContactValidation.fs` — `isValidName`, `isValidPhone`, `isValidEmail`, `normalizePhone`, `normalizeName`, `normalizeEmail`
- `src/Services/ContactOperations.fs` — shared kernel: `emptyStore`, `allContacts`, `validateFields`, `isDuplicateContact`, `tryFindContact`
- `src/Services/AddContact.fs` — `tryAddContact`
- `src/Services/ShowAllContacts.fs` — `showAllContacts`

## Responsibilities
- All field validation rules and normalizers (single source of truth — other members call these, never re-implement).
- Duplicate detection (same normalized name AND phone).
- Add-contact operation returning a NEW immutable store.
- Show-all query ordered by name.

## Signatures
```fsharp
tryAddContact : ContactStore -> string -> string -> string -> OperationResult<ContactStore * Contact>
showAllContacts : ContactStore -> Contact list
```

## Dependencies (read-only)
`ContactManager.Models` types only. Your files compile FIRST in `Services.fsproj` (before all feature files) — other members depend on your validation/kernel.

## Testing
Suggest `check` lines for `verify.fsproj`: valid add, each validation error, duplicate rejection, immutability.

## Integration
Submit files as-is; coordinator adds Compile entries after `ContactValidation.fs`/`ContactOperations.fs` in `Services.fsproj`.
