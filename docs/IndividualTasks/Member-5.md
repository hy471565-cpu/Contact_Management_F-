# Member 5 — Edit Contact: Dedicated Edit Mode

**Branch:** `feature/member5-edit-contact`
**Official requirement:** C. Edit contact details.

## Objectives

Improve the edit UX in `src/App/MainForm.fs`. Currently Edit loads the selected
contact into the input boxes and immediately saves — there is no cancel and no
visual "editing" state.

Implement a proper edit mode:

1. Add an `isEditing` flag and an **editing banner** (a `Label` or `GroupBox`
   title change, e.g. status text "Editing: <name> — press Save or Cancel").
2. When the user clicks **Edit** on a selected row: populate fields, set
   `isEditing <- true`, change the **Add** button text to **Save**, and show a
   **Cancel** button (enable/hide as needed).
3. Clicking **Save** (formerly Add) while editing calls
   `ContactOperations.tryUpdateContact` with the selected id; on success exit
   edit mode, refresh, persist.
4. Clicking **Cancel** restores the fields to the contact's stored values (or
   clears them) and exits edit mode.
5. Guard: clicking Edit with no selection shows the existing info message;
   starting Add while editing should be blocked or switch modes explicitly.
6. Keep all business logic in `ContactOperations` — the form only orchestrates.

## Files

- Modify: `src/App/MainForm.fs` only.
- Create: `tests/Member5Tests.fs` — since WinForms is hard to unit test, write
  tests for the *logic you can extract*: e.g. move "should allow save" decision
  into a small pure helper `canSaveEdit isEditing hasSelection` inside
  `ContactOperations.fs` or a new `src/Application/EditState.fs`, and test that.
  Register new files in the relevant `.fsproj`.

## Do NOT modify

- `ContactOperations` add/search/delete functions' behavior.
- `Domain`, `Infrastructure`.
- Keep `describeError` intact (Member 2 may add arms — merge carefully).

## Tests required

- Whatever pure helpers you extract must have tests (edit-mode state machine,
  validation-before-save path via `tryUpdateContact`).
- Existing tests must still pass.

## Acceptance criteria

- Build 0 errors.
- Manual demo: select contact → Edit → modify → Save → grid updates; Cancel
  reverts; Add button does not create duplicates while editing.
- `dotnet test` passes.

## Suggested commits

- `feat(ui): dedicated edit mode with save/cancel in main form`
- `test: edit-mode state helper tests`
