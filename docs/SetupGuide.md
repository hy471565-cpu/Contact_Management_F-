# Setup Guide

## 1. Install prerequisites

- **.NET SDK 10.x** — https://dotnet.microsoft.com/download (developed with 10.0.301).
- **Git** — https://git-scm.com/download/win
- **Windows** — required for the WinForms app (`net10.0-windows`).

Verify:

```bash
dotnet --version   # should be 10.x
```

## 2. Open the project

Open the `FSharp-Contact-Management-System-Copy` folder in your terminal or IDE.

```bash
cd path\to\FSharp-Contact-Management-System-Copy
```

## 3. Build

```bash
dotnet build ContactManager.slnx
```

Expected output: `Build succeeded. 0 Error(s)` (FS0760 warnings are harmless).

## 4. Run the app

```bash
dotnet run --project src/UI/UI.fsproj
```

The main window opens. Contacts are saved automatically to
`%LocalAppData%\ContactManager\contacts.json`.

## 5. Verify

```bash
dotnet fsi scripts/verify.fsx
```

Expected: `ALL CHECKS PASSED` — 34 checks covering every feature.

> **Smart App Control note:** Windows machines with Smart App Control = On
> may block freshly built unsigned DLLs (`0x800711C7`). This is an OS security
> feature. The `verify.fsx` script compiles in memory and is unaffected.
> Do not disable security features without instructor approval.

## 6. Project layout

```
ContactManager.slnx     solution (SDK-style .slnx)
src/Models/             Contact.fs, PhoneNumber.fs, ContactStore.fs,
                        EditLogic.fs — records + shared types (no deps)
src/Services/           ContactValidation.fs + one file per feature:
                        ContactOperations.fs (shared kernel), AddContact/
                        ShowAllContacts/SearchByName/SearchByPhone/
                        SearchAll/EditContact/DeleteContact/ExportContacts/
                        ImportContacts.fs — pure Map ops
src/Infrastructure/     ContactRepository.fs, AuditLog.fs — JSON persistence
src/UI/                 MainForm.fs, Program.fs — WinForms UI
scripts/                verify.fsx (34-check smoke test), run-app.fsx launcher
docs/                   architecture
```

## 7. F# notes for contributors

- `.fs` files compile **in order** — new files must be added to the `.fsproj`
  `<Compile Include>` list in dependency order.
- `let` bindings inside a class are always private — do not write `let private`.
- Instance members can't be referenced from `do` blocks via `this`; initialize
  UI in a member called from `Program.fs` (see `MainForm.Initialize`).
