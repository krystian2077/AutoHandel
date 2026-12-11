# Changelog

All notable changes to AutoHandel. Format based on [Keep a Changelog](https://keepachangelog.com/).

## [Unreleased]

### Added
- Solution `AutoHandel.sln` with 4 projects (Domain, Application, Infrastructure, Presentation – MAUI, Windows only)
  and 4 xUnit test projects; references follow the Clean Architecture dependency rule.
- Shared build settings (`Directory.Build.props`), central package versions (`Directory.Packages.props`),
  `.editorconfig`, `.gitignore`, `global.json` (SDK 10.0.4xx).
- Database scripts `db/001_schema.sql`, `db/002_reference_data.sql` and generator `db/generate_schema.py`.
- `db/check_schema.sql`: read-only summary of tables, foreign keys and indexes (33 tables, 46 FKs, 99 indexes).
- Project documentation in `docs/` and Claude Code commands in `.claude/commands/`.
