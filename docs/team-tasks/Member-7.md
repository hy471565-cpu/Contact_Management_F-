# Member 7 — CSV Management (Export & Import)

## Assigned feature
Export all contacts to CSV and import contacts from CSV with full validation.

## Files you own (do not touch any other file)
- `src/Services/ExportContacts.fs`
- `src/Services/ImportContacts.fs`

## Required functions & signatures

`ExportContacts.fs` — module `ExportContacts`:

```fsharp
val escapeField : value: string -> string
val toCsv : contacts: Contact list -> string
val trySaveCsv : path: string -> csv: string -> Result<unit, string>
val exportStore : store: ContactStore -> path: string -> Result<unit, string>
```

- Header `Name,Phone,Email`; CRLF rows; fields containing `,` `"` CR LF are quoted with `"` doubled.
- Empty contact list → header-only CSV.
- IO failures return `Error message`, never throw.

`ImportContacts.fs` — module `ImportContacts`:

```fsharp
type ImportRejection = { Line: int; Reason: string; Raw: string }
type ImportResult = { Store: ContactStore; Imported: int; Rejected: int; Rejections: ImportRejection list }

val parseCsv : text: string -> string list list
val importCsv : store: ContactStore -> csv: string -> ImportResult
val tryImportFile : store: ContactStore -> path: string -> Result<ImportResult, string>
```

- `parseCsv`: quoted fields, `""` escapes, CRLF/LF, BOM, embedded newlines; malformed input never crashes.
- `importCsv`: optional header row skipped; each row must have exactly 3 fields; every row goes through `AddContact.tryAddContact` so validation + duplicate rules are reused, never duplicated; store grows only by valid rows.
- `tryImportFile`: file-read errors → `Error message`.

## Dependencies (read-only, coordinator-owned)
- `ContactManager.Models`: `Contact`, `ContactStore`, `ContactError`
- `ContactManager.Services.AddContact`: `tryAddContact` (shared add path — allowed dependency, it is the canonical validation entry point)
- `ContactManager.Services.ContactOperations`: `allContacts` (export ordering)

## Expected behavior
- Export→Import round-trip preserves data.
- Invalid/duplicate/malformed rows are rejected with line number + reason; valid rows still import.
- Empty file or header-only file → `Imported=0, Rejected=0`, no crash.

## Testing requirements
Provide suggested `check` lines for `scripts/verify.fsx`: export header/escaping, empty export, import valid+header, invalid rows rejected with reasons, duplicates (vs store and within file), quoted commas, empty/malformed file.

## Integration instructions
1. Submit both `.fs` files as-is.
2. Coordinator adds two `<Compile Include>` entries to `Services.fsproj` (after `DeleteContact.fs`).
3. Coordinator wires Export CSV (`SaveFileDialog`) and Import CSV (`OpenFileDialog`) buttons in `MainForm.fs`, then persists via `ContactRepository.save` and refreshes the grid.
