# Member 4 — Phone Number: Normalization & Search

**Branch:** `feature/member4-phone-search`
**Official requirement:** B. Search contacts by phone number.

## Objectives

1. Create a proper phone type in the Domain layer. Add a new file
   `src/Domain/PhoneNumber.fs` (register it in `Domain.fsproj` AFTER `Contact.fs`
   — F# compiles files in order) containing:

   ```fsharp
   namespace ContactManager.Domain

   /// Smart-ish phone representation: keeps display format, exposes digits.
   type PhoneNumber = { Raw: string; Digits: string }

   module PhoneNumber =
       val tryCreate: raw:string -> Result<PhoneNumber, string>
       val normalize: raw:string -> string        // digits only
       val isValid: raw:string -> bool            // 7-15 digits
       val formatDisplay: p:PhoneNumber -> string // e.g. "+1 (555) 123-4567" if parseable
   ```

   `formatDisplay` may be simple (group digits) — document its rules.

2. In `src/Application/ContactOperations.fs`:
   - Add `searchByPhonePartial store query` — substring match on normalized
     digits (e.g. "555123" matches), returning `Contact list`.
   - Keep `searchByPhone` (exact match) unchanged in behavior.
   - Optionally refactor `searchByPhone` to use `PhoneNumber.normalize`.

3. Keep `Contact.Phone` as `string` (do NOT change the record — it would break
   other members' code). The `PhoneNumber` type is used by search/validation.

## Files

- Create: `src/Domain/PhoneNumber.fs`; modify `src/Domain/Domain.fsproj`
- Modify: `src/Application/ContactOperations.fs` (phone-search region only)
- Create: `tests/Member4Tests.fs` + register in `tests/Tests.fsproj`

## Do NOT modify

- `Contact` record fields, `searchByName`, add/update/delete logic.
- `MainForm.fs` (UI wiring optional, not required).

## Tests required

- `PhoneNumber.tryCreate` accepts/rejects correctly.
- `normalize` strips formatting.
- `searchByPhonePartial` matches substrings of digits.
- `searchByPhone` still requires exact digit match.
- Round-trip: format → normalize → same digits.

## Acceptance criteria

- Build 0 errors; all tests pass.
- Existing `searchByPhone` tests still green.

## Suggested commits

- `feat(domain): PhoneNumber type with normalization and formatting`
- `feat(application): partial phone digit search`
- `test: phone normalization and search tests`
