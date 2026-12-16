# Member 5 — Infrastructure (Persistence)

## Files you own
- `src/Infrastructure/ContactRepository.fs` — `load`, `save`
- `src/Infrastructure/Infrastructure.fsproj`

## Responsibilities
- Load/save the `ContactStore` as a JSON array at `%LocalAppData%\ContactManager\contacts.json` (path overridable via `path option` — used by scripts/tests).
- Return empty store on missing/corrupt file; never throw on load.
- Create directory on save.

## Signatures
```fsharp
load : path: string option -> ContactStore
save : store: ContactStore -> path: string option -> unit
```

## Dependencies (read-only)
`ContactManager.Models` + `ContactManager.Services.ContactOperations.allContacts` (for ordered serialization).

## Rules
- This is the ONLY file doing file IO for contacts — keep it here, not in Services or UI.
- JSON via `System.Text.Json`, camelCase, indented.

## Testing
Suggest `check` lines for `verify.fsx`: save/load round-trip, missing file → empty store, corrupt file → empty store.

## Integration
Submit files as-is; coordinator keeps `Infrastructure.fsproj` references to Models + Services.
