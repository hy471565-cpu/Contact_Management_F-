# Member 1 — Models (Core Types)

## Files you own
- `src/Models/Contact.fs` — `ContactId`, `Contact` record
- `src/Models/PhoneNumber.fs` — `PhoneNumber` record + `normalize`/`isValid`/`tryCreate`/`formatDisplay`
- `src/Models/ContactStore.fs` — `ContactStore`, `ContactError`, `OperationResult<'T>`
- `src/Models/Models.fsproj`

## Responsibilities
- Define the immutable contact record and all shared types used by every layer.
- Keep this project dependency-free (no Services/UI/Infrastructure references).

## Rules
- Do NOT add business logic here — models are pure data + simple helpers.
- `ContactStore` must stay `Map<ContactId, Contact>`.
- Compile order inside `Models.fsproj`: Contact → PhoneNumber → ContactStore → EditLogic (EditLogic.fs is NOT yours — see Member 4).

## Testing
Suggest `check` lines for `scripts/verify.fsx` via the coordinator (e.g. record fields, PhoneNumber.normalize/tryCreate).

## Integration
Submit files as-is; coordinator merges `<Compile Include>` entries into `Models.fsproj`.
