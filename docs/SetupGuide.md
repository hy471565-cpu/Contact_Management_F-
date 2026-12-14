# Setup Guide

## 1. Install prerequisites

- **.NET SDK 10.x** — https://dotnet.microsoft.com/download (developed with 10.0.301).
- **Git** — https://git-scm.com/download/win
- **Windows** — required for the WinForms app (`net10.0-windows`).

Verify:

```bash
dotnet --version   # should be 10.x
git --version
```

## 2. Clone

```bash
git clone https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy.git
cd FSharp-Contact-Management-System-Copy
```

## 3. Build

```bash
dotnet build ContactManager.slnx
```

Expected output: `Build succeeded. 0 Error(s)` (FS0760 warnings are harmless).

## 4. Run the app

```bash
dotnet run --project src/App/App.fsproj
```

The main window opens. Contacts are saved automatically to
`%LocalAppData%\ContactManager\contacts.json`.

## 5. Run tests

```bash
dotnet test ContactManager.slnx
```

Expected: `Passed! - Failed: 0, Passed: 17`.

> **Smart App Control note:** Windows 11 machines with Smart App Control = On
> may block freshly built unsigned DLLs (`0x800711C7`). This is an OS security
> feature. Options: run tests on another machine, or temporarily allow the app
> when Windows prompts. Do not disable security features without instructor
> approval.

## 6. Project layout

```
ContactManager.slnx     solution (SDK-style .slnx)
src/Domain/             Contact.fs — record + validation
src/Application/        ContactOperations.fs — pure Map operations
src/Infrastructure/     ContactRepository.fs — JSON persistence
src/App/                MainForm.fs, Program.fs — WinForms UI
tests/                  xUnit tests
docs/                   architecture, team tasks, prompts
```

## 7. F# notes for contributors

- `.fs` files compile **in order** — new files must be added to the `.fsproj`
  `<Compile Include>` list in dependency order.
- `let` bindings inside a class are always private — do not write `let private`.
- Instance members can't be referenced from `do` blocks via `this`; initialize
  UI in a member called from `Program.fs` (see `MainForm.Initialize`).
