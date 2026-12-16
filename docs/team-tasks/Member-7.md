# Member 7 — CSV Bonus, Scripts & Docs

## Files you own
- `src/Services/ExportContacts.fs` — `escapeField`, `toCsv`, `trySaveCsv`, `exportStore`
- `src/Services/ImportContacts.fs` — `parseCsv`, `importCsv`, `tryImportFile`, `ImportResult`, `ImportRejection`
- `scripts/verify.fsx` — the 33-check smoke test
- `scripts/run-app.fsx` — the fsi app launcher
- `README.md`, `docs/Architecture.md`, `docs/SetupGuide.md`, `ContactManager.slnx`

## Responsibilities
- CSV export with proper escaping (commas, quotes, CR/LF) and header `Name,Phone,Email`.
- CSV import: parser (quotes, `""`, CRLF/LF, BOM), optional header skip, 3-column rows, every row through `AddContact.tryAddContact` (reuses validation + duplicates — do NOT re-implement), `ImportResult` summary with per-line rejection reasons.
- Keep `verify.fsx` comprehensive — add a `check` for every new feature.
- Keep docs accurate (structure, commands, check counts).

## Dependencies (read-only)
`ContactManager.Models` + `ContactOperations.allContacts` + `AddContact.tryAddContact` (canonical add path — allowed shared dependency).

## Rules
- IO errors return `Result.Error`, never throw.
- Import must be atomic per-row: invalid/duplicate rows rejected, valid rows still imported into a NEW store.

## Testing
`verify.fsx` IS your test suite — extend it, run `dotnet fsi scripts/verify.fsx`, must print `ALL CHECKS PASSED`.

## Integration
Submit files as-is; coordinator adds the two Compile entries to `Services.fsproj` and wires the Export/Import CSV buttons.
