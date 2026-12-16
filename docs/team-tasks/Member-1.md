# Member 1 — Add Contact & Show All

## Assigned feature
Add new contacts (name, phone, email) and display all contacts.

## Files you own (do not touch any other file)
- `src/Services/AddContact.fs`
- `src/Services/ShowAllContacts.fs`

## Required functions & signatures

`AddContact.fs` — module `AddContact` (namespace `ContactManager.Services`):

```fsharp
val tryAddContact :
    store: ContactStore -> name: string -> phone: string -> email: string
    -> OperationResult<ContactStore * Contact>
```

- Returns `Ok (newStore, contact)` on success — the store is a NEW immutable `Map`; the input store is never mutated.
- Returns `Error ContactError` on validation failure or duplicate.
- Trims name/phone, normalizes email via `ContactValidation.normalizeEmail`, generates `ContactId` via `Guid.NewGuid()`.

`ShowAllContacts.fs` — module `ShowAllContacts`:

```fsharp
val showAllContacts : store: ContactStore -> Contact list
```

- Returns every contact ordered by name (delegates to `ContactOperations.allContacts`).

## Dependencies (read-only, coordinator-owned — do NOT modify)
- `ContactManager.Models`: `Contact`, `ContactId`, `ContactStore`, `ContactError`, `OperationResult`
- `ContactManager.Services.ContactValidation`: `isBlank`, `isValidName`, `isValidPhone`, `isValidEmail`, `normalizeEmail`
- `ContactManager.Services.ContactOperations`: `validateFields`, `isDuplicateContact`, `allContacts`

Validation and duplicate rules are implemented in the shared files — your module must CALL them, never re-implement them.

## Expected behavior
- Empty/blank name → `Error EmptyName`; name >100 chars → `Error NameTooLong`; bad format → `Error InvalidName`.
- Phone must be 7–15 digits, no letters → else `Error InvalidPhone`.
- Invalid email → `Error InvalidEmail`.
- Same normalized name AND phone already in store → `Error DuplicateContact`.

## Testing requirements
Provide 3–5 suggested `check` lines for `scripts/verify.fsx` (coordinator integrates them). Cover: valid add, each validation error, duplicate rejection, immutability (original store unchanged), show-all ordering.

## Integration instructions
1. Submit your two `.fs` files exactly as named.
2. Coordinator adds `<Compile Include>` entries to `Services.fsproj` in this order: after `ContactOperations.fs`, alongside other feature files (order among feature files does not matter).
3. Coordinator wires the Add/Show All buttons in `MainForm.fs` to your public functions.
