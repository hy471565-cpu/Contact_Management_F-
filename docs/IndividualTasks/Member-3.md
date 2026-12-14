# Member 3 — Search by Name: Ranking & Matching

**Branch:** `feature/member3-name-search`
**Official requirement:** B. Search contacts by name.

## Objectives

Upgrade name search from a flat filter to a ranked search while keeping the
existing signature `searchByName store query : Contact list` working:

1. In `src/Application/ContactOperations.fs` add a new pure function:

   ```fsharp
   /// Returns contacts ranked by match quality.
   /// Score: exact normalized match = 3, starts-with = 2, substring = 1.
   let searchByNameRanked (store: ContactStore) (query: string) : (Contact * int) list
   ```

   Implementation hints: compute `ContactValidation.normalizeName` for query and
   each contact; score per rules above; sort by score descending then name.

2. Keep `searchByName` implemented in terms of the ranked version (or leave as-is
   if simpler — but do not break existing tests).

3. Optionally add `searchAll store query` that searches name OR phone OR email
   (name ranked first) — only if time permits; must be a new function, not a
   rewrite of existing ones.

## Files

- Modify: `src/Application/ContactOperations.fs` (add new functions AFTER the
  existing `searchByName`; do not change existing function bodies except to call
  the ranked version if you choose).
- Create: `tests/Member3Tests.fs` + register in `tests/Tests.fsproj`.

## Do NOT modify

- `searchByPhone`, `tryAddContact`, `tryUpdateContact`, `tryDeleteContact`.
- `src/Domain/Contact.fs` (validation belongs to Member 2/4).
- `MainForm.fs` layout (you may wire `searchByNameRanked` display later — leave
  UI unchanged).

## Tests required

- Exact match ranks highest.
- Prefix match ranks above substring match.
- Case-insensitive and partial matching still works.
- Empty query returns empty.
- Ties broken alphabetically.

## Acceptance criteria

- Build 0 errors; all tests pass.
- `searchByName` behavior unchanged (existing tests still green).

## Suggested commits

- `feat(application): ranked name search with match scoring`
- `test: name search ranking and matching tests`
