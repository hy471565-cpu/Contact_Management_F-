# Git Workflow

## Repository

- Official repo: `https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy`
- Never use the old repo `Contact-Management-System`.
- Never force-push, never delete branches or existing work.

## Branching

- `main` — stable, always buildable.
- `feature/core-contact-management` — Member 1's core implementation (PR → `main`).
- `feature/memberN-<topic>` — one branch per member (see `TeamContributions.md`).

## Per-member workflow

```bash
git clone https://github.com/hy471565-cpu/FSharp-Contact-Management-System-Copy.git
cd FSharp-Contact-Management-System-Copy
git checkout main && git pull
git checkout -b feature/memberN-<topic>
# ... implement, build, test ...
git add -A
git commit -m "<descriptive message>"
git push -u origin feature/memberN-<topic>
# open a Pull Request on GitHub targeting main
```

## Rules

- Commit with **your own** GitHub identity (`git config user.name/user.email`).
- Write meaningful commit messages (see each member's task file for suggestions).
- Every PR must build (`dotnet build ContactManager.slnx`) and pass
  `dotnet test ContactManager.slnx` where the environment permits.
- Review at least one teammate's PR.
- Resolve `Tests.fsproj`/`MainForm.fs`/`ContactOperations.fs` conflicts by
  keeping both sides' additions.

## Deadline

The instructor requires all GitHub contributions to be recorded **at least
five days before the project discussion date**. The discussion date is set by
the instructor — confirm it and work backwards. Aim to have all PRs reviewed
and merged 5+ days ahead.
