# Member 3 — Search Services

## Files you own
- `src/Services/SearchByName.fs` — `searchByName`, `searchByNameRanked`
- `src/Services/SearchByPhone.fs` — `searchByPhone`, `searchByPhonePartial`
- `src/Services/SearchAll.fs` — `searchAll`

## Responsibilities
- Name search: partial, case-insensitive; ranked variant (exact=3/prefix=2/substring=1).
- Phone search: exact normalized digits + partial (≥3 digits substring).
- Combined search across name, phone digits, email.

## Signatures
```fsharp
searchByName : ContactStore -> string -> Contact list
searchByNameRanked : ContactStore -> string -> (Contact * int) list
searchByPhone : ContactStore -> string -> Contact list
searchByPhonePartial : ContactStore -> string -> Contact list
searchAll : ContactStore -> string -> Contact list
```

## Dependencies (read-only)
`ContactManager.Models` + `ContactValidation.normalizeName/normalizePhone/normalizeEmail` (Member 2's file — call it, don't modify).

## Rules
- Blank/too-short queries return `[]`, never all contacts.
- Pure functions; sorted by name; immutable.

## Testing
Suggest `check` lines for `verify.fsx`: partial/case-insensitive name match, ranked order, phone partial/exact, <3-digit rejection, searchAll field hits.

## Integration
Submit files as-is; coordinator adds Compile entries in `Services.fsproj` after `ContactOperations.fs`.
