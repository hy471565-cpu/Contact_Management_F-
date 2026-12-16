# Member 3 — Search by Phone

## Assigned feature
Search contacts by phone number with normalization and partial matching.

## Files you own (do not touch any other file)
- `src/Services/SearchByPhone.fs`

## Required functions & signatures

Module `SearchByPhone` (namespace `ContactManager.Services`):

```fsharp
val searchByPhone : store: ContactStore -> query: string -> Contact list

val searchByPhonePartial : store: ContactStore -> query: string -> Contact list
```

- `searchByPhone`: EXACT match on normalized digits (digits only, all non-digits stripped); blank/no-digit query → `[]`.
- `searchByPhonePartial`: substring match on normalized digits; requires ≥3 digits in query (shorter → `[]`); results sorted by name.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `Contact`, `ContactStore`, `PhoneNumber`
- `ContactManager.Services.ContactValidation`: `normalizePhone`

## Expected behavior
- "+1 (555) 123-4567" and "15551234567" are the same number.
- Partial query "555123" matches "+1 (555) 123-4567".
- Query with fewer than 3 digits returns `[]` (avoids matching everything).
- Pure function, immutable — input store unchanged.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: exact match, partial match, <3-digit rejection, formatting-insensitivity ("+1 (555)..." vs digits).

## Integration instructions
1. Submit `SearchByPhone.fs` as-is.
2. Coordinator adds one `<Compile Include>` to `Services.fsproj`.
3. Coordinator points the "Search by Phone" button at `SearchByPhone.searchByPhonePartial`.
