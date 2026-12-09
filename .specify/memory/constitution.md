<!--
Sync Impact Report
- Version change: (unfilled template) → 1.0.0
- Modified principles: none (initial ratification)
- Added sections: Core Principles I–V, Technology & Security Constraints,
  Development Workflow, Governance
- Removed sections: none
- Follow-up TODOs: none
-->
# TodoApp Constitution

## Core Principles

### I. Clear Code, Albanian Comments
Code MUST be readable and simple. Comments MUST be written in Albanian, short, and only where
the meaning is not obvious. Identifiers (classes, methods, variables) MUST be in English
(PascalCase / camelCase); user-facing text MUST be in Albanian.
Rationale: keeps the codebase consistent and approachable for the team.

### II. Tests for Every New Function (NON-NEGOTIABLE)
Every new function or behavior MUST ship with xUnit tests in the same change. A change that
adds logic without tests MUST NOT be merged.
Rationale: tests protect behavior as the app grows.

### III. No Secrets in the Repository
Passwords, keys, tokens and connection secrets MUST NOT appear in source code, config files or
repository history. Secrets MUST come from environment variables or a user-secrets store.
Rationale: leaked secrets are costly and hard to revoke from git history.

### IV. Server-Side Validation
All input MUST be validated on the server (model validation and `ModelState.IsValid`), even if
client-side validation exists. POST actions MUST use `ValidateAntiForgeryToken` and bind only
the required fields via `[Bind(...)]`.
Rationale: client-side checks can be bypassed.

### V. Changes via Branch and Pull Request
Changes MUST be made on a branch and merged through a Pull Request. Direct commits to `main`
MUST NOT be made.
Rationale: enables review and keeps `main` stable.

## Technology & Security Constraints

- ASP.NET Core 10 MVC (no Razor Pages, no Blazor), C# with nullable enabled.
- SQLite via Entity Framework Core; no authentication in this version.
- Controllers MUST use `async/await`.
- New NuGet packages MUST NOT be added without stating the reason.

## Development Workflow

- Run `dotnet build` and `dotnet test` after significant changes; both MUST pass before a PR
  is opened.
- Each PR MUST be reviewed against this constitution before merge.

## Governance

This constitution supersedes other practices. Amendments require a documented change, a PR,
and a version bump following semantic versioning (MAJOR: principle removal/redefinition;
MINOR: new or materially expanded principle; PATCH: wording clarifications). Compliance MUST be
checked in every PR review.

**Version**: 1.0.0 | **Ratified**: 2026-12-09 | **Last Amended**: 2026-12-09
