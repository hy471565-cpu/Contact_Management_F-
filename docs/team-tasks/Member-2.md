# Member 2 — Search by Name

## Assigned feature
Search contacts by name: partial matching, case-insensitive.

## Files you own (do not touch any other file)
- `src/Services/SearchByName.fs`

## Required functions & signatures

Module `SearchByName` (namespace `ContactManager.Services`):

```fsharp
val searchByName : store: ContactStore -> query: string -> Contact list

val searchByNameRanked : store: ContactStore -> query: string -> (Contact * int) list
```

- `searchByName`: partial, case-insensitive substring match on normalized name; blank query → `[]`; results sorted by name.
- `searchByNameRanked`: scoring — exact normalized match = 3, starts-with = 2, substring = 1; sorted by score descending then name; blank query → `[]`.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `Contact`, `ContactStore`
- `ContactManager.Services.ContactValidation`: `normalizeName`

## Expected behavior
- "ali" matches "Alice Smith" and "Alicia Jones".
- Case is ignored ("ALI" = "ali").
- Whitespace-only query returns an empty list, never all contacts.
- Pure function: no mutation, no side effects.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: partial match, case-insensitivity, empty query, ranked ordering (exact > prefix > substring).

## Integration instructions
1. Submit `SearchByName.fs` as-is.
2. Coordinator adds one `<Compile Include>` to `Services.fsproj` (after `ContactOperations.fs`).
3. Coordinator points the "Search by Name" button (and Enter key in the search box) at `SearchByName.searchByName`.
