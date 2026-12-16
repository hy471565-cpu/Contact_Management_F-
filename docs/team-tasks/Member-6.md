# Member 6 — UI (WinForms)

## Files you own
- `src/UI/MainForm.fs` — the entire form
- `src/UI/Program.fs` — STAThread entry point
- `src/UI/UI.fsproj`

## Responsibilities
- All WinForms controls: name/phone/email inputs, search box, DataGridView, buttons (Add, Search by Name, Search by Phone, Search All, Show All, Edit, Delete, Clear Fields, Export CSV, Import CSV, Cancel).
- Event handlers, keyboard shortcuts (Enter=save/search, F5=show all, Del=delete, double-click=edit), empty-state label, status bar.
- Read input → call Services feature modules → update grid/messages → persist via `ContactRepository.save`.

## Rules
- UI holds ONLY state (`store`, `currentFilter`, `editMode`) — zero business logic. All logic comes from Services.
- Do NOT modify Services/Models files — if a function is missing, ask the coordinator.
- Keep the visual design unchanged.

## Dependencies (read-only)
`ContactManager.Models` + `ContactManager.Services` feature modules + `ContactManager.Infrastructure.ContactRepository`.

## Testing
Manual verification via `dotnet fsi scripts/run-app.fsx` (coordinator runs it); suggest `check`-style scenarios in your notes.

## Integration
Submit files as-is; coordinator is the only one who edits button→module wiring if signatures change.
