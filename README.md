# F# Contact Management System

University project (Project 8): a program to manage a list of contacts —
adding, updating, searching and deleting contacts — built with **F#**, **.NET**,
**Windows Forms** and functional programming techniques.

## Features (official requirements + team extensions)

| Requirement | Implementation |
|---|---|
| A. Add contacts (name, phone, email) | `AddContact.tryAddContact` + **Add** button; strict validation (name 2–100 chars, phone 7–15 digits/no letters, email format), normalized email storage, duplicate detection |
| B. Search by name (partial, case-insensitive) | `SearchByName.searchByName` + `searchByNameRanked` (match scoring) + **Search by Name** |
| B. Search by phone (partial digits) | `SearchByPhone.searchByPhone` (exact) + `searchByPhonePartial` (digit-substring, used by **Search by Phone**) |
| B+. Search all fields | `SearchAll.searchAll` (name OR phone digits OR email) + **Search All** button |
| C. Edit contact details | `EditContact.tryUpdateContact` + dedicated edit mode (**Edit** → **Save**/**Cancel**) |
| D. Delete contacts | `DeleteContact.tryDeleteContact` + `tryDeleteContacts` (batch) + confirmation dialog + JSON-lines audit log |
| Map/Record storage | `Contact` F# record stored in an immutable `Map<ContactId, Contact>` |
| FP search/update techniques | Pure functions, `Result`/`Option`, immutable updates, `EditMode` state machine |
| Windows Forms UI | `src/App/MainForm.fs` — keyboard shortcuts (Enter=save, F5=show all, Del=delete), empty-state label, double-click to edit |
| Persistence | JSON file via `ContactRepository` (`%LocalAppData%\ContactManager\contacts.json`) + `AuditLog` (`audit.log`) |
| Bonus: CSV export/import | `ExportContacts.toCsv`/`exportStore` (**Export CSV** + SaveFileDialog) and `ImportContacts.parseCsv`/`importCsv`/`tryImportFile` (**Import CSV** + OpenFileDialog) with validation, duplicate rejection and import summary |

## Requirements-to-code mapping

- **Domain** (`src/Domain/Contact.fs`): `Contact` record, `ContactId`, `ContactValidation`.
- **Application** (`src/Application/`): one file per feature —
  `ContactOperations.fs` (shared kernel: `ContactStore = Map<ContactId, Contact>`,
  `ContactError`, `validateFields`, `isDuplicateContact`, `tryFindContact`,
  `allContacts`), `AddContact.fs`, `ShowAllContacts.fs`, `SearchByName.fs`,
  `SearchByPhone.fs`, `SearchAll.fs`, `EditContact.fs`, `DeleteContact.fs`,
  `ExportContacts.fs`, `ImportContacts.fs`, `EditLogic.fs` (edit-mode state
  machine). All pure.
- **Infrastructure** (`src/Infrastructure/ContactRepository.fs`): `load`/`save` JSON persistence.
- **Presentation** (`src/App/`): `MainForm.fs` (UI), `Program.fs` (entry point).
- **Tests** (`tests/`): xUnit tests for every operation and persistence.

## Prerequisites

- .NET SDK 10.x (developed with 10.0.301) on **Windows** (required for WinForms).
- Git.

## Build

```bash
dotnet build ContactManager.slnx
```

## Run

```bash
dotnet run --project src/App/App.fsproj
```

On machines where Smart App Control / WDAC blocks the unsigned built
dependencies (`Domain.dll`, `Application.dll`, `Infrastructure.dll`),
launch the same application from source instead — F# Interactive
compiles in memory, so no unsigned file images are loaded:

```bash
dotnet fsi scripts/run-app.fsx   # opens the full Contact Manager UI
```

Contacts persist between runs in `%LocalAppData%\ContactManager\contacts.json`.

## Test

```bash
dotnet test ContactManager.slnx
```

The suite contains **40 xUnit tests** (17 core + 23 member-task tests).
In CI (`.github/workflows/ci.yml`) all tests execute and pass on the
Windows runner; locally, Smart App Control may block unsigned test DLLs.

Smoke-test alternative that does not require building the solution
(useful on machines where Smart App Control blocks unsigned DLLs):

```bash
dotnet fsi scripts/verify.fsx   # 30 checks; exits non-zero on failure
```

> Note: on machines with **Smart App Control** enabled, freshly built
> unsigned assemblies (`App.dll` and project DLLs) can be blocked from
> loading by the OS — `dotnet run` and `dotnet test` may then fail with
> `An Application Control policy has blocked this file`
> (`0x800711C7`, CodeIntegrity events 3033/3077). This is an OS-level
> security policy, not a code issue. Fully supported workarounds:
> `dotnet fsi scripts/run-app.fsx` (GUI) and
> `dotnet fsi scripts/verify.fsx` (30 logic checks). The permanent fix for
> distributed binaries is Authenticode signing with a publicly trusted
> code-signing certificate (e.g. Azure Trusted Signing).

## Architecture

```
Domain  ->  Application  ->  Infrastructure  ->  App (WinForms)
                ^                                  |
                +----------- Tests -----------------+
```

See `docs/Architecture.md` for details.

## Team collaboration

See `docs/TeamContributions.md` for the 7-member responsibility table and
`docs/IndividualTasks/` for per-member assignments and ready-to-use prompts.
Git workflow rules are in `docs/GitWorkflow.md`.
