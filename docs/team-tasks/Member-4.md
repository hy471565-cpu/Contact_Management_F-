# Member 4 — Search All

## Assigned feature
Combined search across Name, Phone digits, and Email in one query.

## Files you own (do not touch any other file)
- `src/Services/SearchAll.fs`

## Required functions & signatures

Module `SearchAll` (namespace `ContactManager.Services`):

```fsharp
val searchAll : store: ContactStore -> query: string -> Contact list
```

- Matches a contact when the query hits ANY of: normalized name (exact/prefix/substring), normalized phone digits (≥3 digits, substring), or email (case-insensitive substring).
- Blank query → `[]`. Results deduplicated and sorted by name.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `Contact`, `ContactStore`, `PhoneNumber`
- `ContactManager.Services.ContactValidation`: `normalizeName`, `normalizeEmail`

## Expected behavior
- "alice" matches by name; "555123" matches by phone digits; "@x.com" matches by email.
- One query can match different fields on different contacts.
- Pure and immutable.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: name hit, phone-digit hit, email hit, no-match case, blank query.

## Integration instructions
1. Submit `SearchAll.fs` as-is.
2. Coordinator adds one `<Compile Include>` to `Services.fsproj`.
3. Coordinator points the "Search All" button at `SearchAll.searchAll`.
