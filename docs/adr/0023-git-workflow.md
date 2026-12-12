# ADR-023: Git workflow – protected main, one pull request per step

Status: accepted (12.12.2026)

## Context

Until lab 1 some branches were merged locally and two branches (`feat/infrastructure`, `chore/architecture-ci`)
were pushed without pull requests; the local `main` was behind `origin/main`. The repository is also a portfolio:
its history is read by reviewers and future employers.

## Decision

- `main` is protected on GitHub: changes only through a pull request with a green `ci / build-test` check.
- One plan step = one branch (`feat/`, `fix/`, `docs/`, `test/`, `chore/`) = one pull request, merged with
  **squash merge**; the PR title is a Conventional Commit and becomes the commit on `main`.
- No force-push to shared branches and no history rewriting.
- After a stage is shown at a lab, Krystian tags `main` with `labN` and publishes a GitHub Release with notes from
  `CHANGELOG.md`.
- Dependabot keeps NuGet packages and GitHub Actions up to date; its pull requests follow the same rules.

## Consequences

- **Pro:** `main` always builds; every change has a reviewable description and CI result
- **Pro:** linear, readable history for the portfolio
- **Con:** a few minutes of overhead per step (branch, PR, waiting for CI)
