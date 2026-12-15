# Architecture

## Layers

```
src/
  Domain/           net10.0   Contact record + validation (no dependencies)
  Application/      net10.0   Pure contact operations over immutable Map
  Infrastructure/   net10.0   JSON file persistence (depends on Domain + Application)
  App/              net10.0-windows  Windows Forms UI (depends on all)
tests/              net10.0   xUnit tests (depends on Domain + Application + Infrastructure)
```

Dependency direction is strictly downward: App -> Infrastructure -> Application -> Domain.
No circular dependencies.

## Domain (`src/Domain/Contact.fs`)

- `ContactId` = `System.Guid`.
- `Contact` — immutable F# record `{ Id; Name; Phone; Email }`.
- `ContactValidation` — pure functions: `isValidName`, `isValidPhone`,
  `isValidEmail`, `normalizePhone` (digits only), `normalizeName` (trim + lowercase).

## Application (`src/Application/`)

One file per feature so team members can work independently:

| File | Module | Public functions |
|---|---|---|
| `ContactOperations.fs` | `ContactOperations` | shared kernel: `ContactStore`, `ContactError`, `OperationResult`, `emptyStore`, `allContacts`, `validateFields`, `isDuplicateContact`, `tryFindContact` |
| `AddContact.fs` | `AddContact` | `tryAddContact` |
| `ShowAllContacts.fs` | `ShowAllContacts` | `showAllContacts` |
| `SearchByName.fs` | `SearchByName` | `searchByName`, `searchByNameRanked` |
| `SearchByPhone.fs` | `SearchByPhone` | `searchByPhone`, `searchByPhonePartial` |
| `SearchAll.fs` | `SearchAll` | `searchAll` |
| `EditContact.fs` | `EditContact` | `tryUpdateContact` |
| `DeleteContact.fs` | `DeleteContact` | `tryDeleteContact`, `tryDeleteContacts` |
| `EditLogic.fs` | `EditMode` | `beginEdit`, `endEdit`, `isEditing`, `targetId`, `shouldUpdate` |

- `ContactStore = Map<ContactId, Contact>` — immutable F# Map (satisfies the
  "use Map or Record" requirement; we use **both**).
- `ContactError` discriminated union: `EmptyName | NameTooLong | InvalidName |
  InvalidPhone | InvalidEmail | DuplicateContact | ContactNotFound of ContactId |
  NoContactSelected`.
- Every operation returns `Result<_, ContactError>` — errors are values, not exceptions.
- Operations are **pure**: they take a store and return a *new* store; the input
  is never mutated. This is what makes update/delete "immutable".
- Feature modules depend only on the shared kernel (`ContactOperations`) and
  Domain — never on each other or on the UI.

Business rules:

- Name: required, trimmed, ≥ 2 chars.
- Phone: 7–15 digits after normalization.
- Email: `local@domain.tld` shape.
- Duplicate = same normalized name **and** same normalized phone.

## Infrastructure (`src/Infrastructure/ContactRepository.fs`)

- `load (path option) : ContactStore` — reads JSON array of contacts; returns
  empty store if missing/corrupt.
- `save store (path option)` — writes JSON to
  `%LocalAppData%\ContactManager\contacts.json` (override with `Some path`).
- Uses `System.Text.Json`; the store Map is serialized as a flat array.

## Presentation (`src/App/`)

- `MainForm.fs` — single form: name/phone/email inputs, DataGridView,
  Add / Search by Name / Search by Phone / Show All / Edit / Delete /
  Clear Fields buttons, status bar. Holds the `ContactStore` as mutable state
  (UI state only); all domain mutations go through the feature modules
  (`AddContact`, `EditContact`, `DeleteContact`, `SearchByName`, ...).
- `Program.fs` — STAThread entry point.

## Tests (`tests/`)

xUnit + F#. `ContactOperationsTests.fs` covers all five operations, validation,
duplicates and immutability. `RepositoryTests.fs` covers save/load round-trip,
missing file and corrupt file.

## Extension points for team members

- New pure feature functions go in their own file under `src/Application/`
  (e.g. `MyFeature.fs` with `module MyFeature`), then add a
  `<Compile Include>` line to `Application.fsproj` **after**
  `ContactOperations.fs` (respect F# compile order). Do not edit other
  members' feature files — the shared kernel (`ContactOperations.fs`),
  Domain, Infrastructure and MainForm are the only shared surfaces.
- New validation rules go in `Domain/Contact.fs` (`ContactValidation`).
- New UI controls go in `MainForm.fs` `Initialize()`.
- New tests: add a `.fs` file and a `<Compile Include>` line in `Tests.fsproj`.
