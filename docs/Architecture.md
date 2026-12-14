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

## Application (`src/Application/ContactOperations.fs`)

- `ContactStore = Map<ContactId, Contact>` — immutable F# Map (satisfies the
  "use Map or Record" requirement; we use **both**).
- `ContactError` discriminated union: `EmptyName | InvalidName | InvalidPhone |
  InvalidEmail | DuplicateContact | ContactNotFound of ContactId | NoContactSelected`.
- Every operation returns `Result<_, ContactError>` — errors are values, not exceptions.
- Operations are **pure**: they take a store and return a *new* store; the input
  is never mutated. This is what makes update/delete "immutable".

| Function | Official feature |
|---|---|
| `tryAddContact store name phone email` | A. Add |
| `searchByName store query` | B. Search by name (partial, case-insensitive) |
| `searchByPhone store query` | B. Search by phone (exact, normalized digits) |
| `tryUpdateContact store id name phone email` | C. Edit |
| `tryDeleteContact store id` | D. Delete |
| `tryFindContact`, `allContacts` | helpers |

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
  (UI state only); all domain mutations go through `ContactOperations`.
- `Program.fs` — STAThread entry point.

## Tests (`tests/`)

xUnit + F#. `ContactOperationsTests.fs` covers all five operations, validation,
duplicates and immutability. `RepositoryTests.fs` covers save/load round-trip,
missing file and corrupt file.

## Extension points for team members

- New pure functions go in `ContactOperations.fs` or a new file added to
  `Application.fsproj` (respect F# compile order).
- New validation rules go in `Domain/Contact.fs` (`ContactValidation`).
- New UI controls go in `MainForm.fs` `Initialize()`.
- New tests: add a `.fs` file and a `<Compile Include>` line in `Tests.fsproj`.
