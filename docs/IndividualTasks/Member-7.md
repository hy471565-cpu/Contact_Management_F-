# Member 7 — GUI Polish & Integration Verification

**Branch:** `feature/member7-gui-polish`
**Official requirement:** Windows Forms UI + overall quality.

## Objectives

Improve usability and add an automated verification path:

1. In `src/App/MainForm.fs`:
   - Keyboard shortcuts: `Enter` in name/phone/email boxes triggers Add/Save;
     `Delete` key deletes selected; `F5` = Show All. Use `ProcessCmdKey` override
     or `KeyDown` handlers.
   - Empty-state label: when the grid has 0 rows show "No contacts found."
     centered overlay or a dedicated label (simple approach is fine).
   - Double-click a grid row → load it into fields (same as Edit click).
   - Minor layout polish: consistent padding, `MinimumSize`, status bar text
     for result counts (already partially present — improve wording).
2. Create `scripts/verify.fsx` — an F# Interactive script (like a smoke test)
   that `#load`s Domain/Application/Infrastructure sources and runs assertions
   on add/search/edit/delete/persistence, printing PASS/FAIL and exiting
   non-zero on failure. Document running it: `dotnet fsi scripts/verify.fsx`.
3. Update `README.md` test section to mention `verify.fsx` as an alternative
   when Smart App Control blocks `dotnet test`.

## Files

- Modify: `src/App/MainForm.fs` (layout + event handlers only)
- Create: `scripts/verify.fsx`
- Modify: `README.md` (test section only)
- Create: `tests/Member7Tests.fs` only if you extract pure helpers; otherwise
  skip new test files — the fsx script is your verification.

## Do NOT modify

- Business logic in `ContactOperations.fs` (report bugs, don't fix silently —
  open an issue or note in PR).
- `Domain`, `Infrastructure` sources.
- Other members' new files.

## Acceptance criteria

- Build 0 errors.
- `dotnet fsi scripts/verify.fsx` prints ALL CHECKS PASSED.
- Manual check: shortcuts work, empty state shows, double-click fills fields.
- `dotnet test` still passes (no regressions).

## Suggested commits

- `feat(ui): keyboard shortcuts, empty state, row double-click`
- `test: add fsi verification script for environments blocking test DLLs`
- `docs: document verify.fsx in README`
