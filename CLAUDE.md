# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All `dotnet` commands must be run from the `./src` directory.

```bash
dotnet restore
dotnet build --no-restore -warnaserror
dotnet format --verify-no-changes             # check code style (CI enforces this)
dotnet format && csharpier format .           # auto-fix code style
dotnet test --no-restore                      # run xunit tests
dotnet pack --configuration Release -p:Version=<version> --output .
```

CI additionally passes `-p:AssemblyVersion` (pinned to the major) and `-p:FileVersion`; see `.github/workflows/publish-nuget.yml`.

## Architecture

This is a **concrete implementation NuGet library** — eight `sealed record` types, one per file. Six implement the Rich Relational Model interfaces from `Pure.RelationalSchema.RichRelationalModel.Abstractions`; `IndexColumnEFCoreModel` and `ForeignKeyColumnEFCoreModel` are EF Core-only join entities that store column order.

**Dual-surface pattern:** every record exposes two property surfaces:
- The abstract interface contract (e.g. `IEnumerable<ITable> Tables`) — consumed by domain and application code.
- Typed EFCore navigation properties (e.g. `ICollection<TableEFCoreModel> TablesNavigation`) — consumed by EFCore's change tracker and query materialisation. The interface property delegates to the navigation property.

**Record hierarchy:**
- `SchemaEFCoreModel` — top-level; owns `TablesNavigation` and `ForeignKeysNavigation`
- `TableEFCoreModel` — child of schema; owns `ColumnsNavigation` and `IndexesNavigation`; `Columns` orders by `ColumnEFCoreModel.Position`
- `ColumnEFCoreModel` — child of table (through `TableId`), with its `Position` in the table; references `ColumnTypeEFCoreModel` via `TypeNavigation`
- `ForeignKeyEFCoreModel` — child of schema; references two `TableEFCoreModel` instances and owns `ColumnsNavigation`, one `ForeignKeyColumnEFCoreModel` per column pair; `ReferencingColumns` and `ReferencedColumns` are both projected from these rows ordered by `Position`, so a pair is never split
- `ForeignKeyColumnEFCoreModel` — child of foreign key; one pair: `Position`, referencing and referenced column
- `IndexEFCoreModel` — child of table; owns `ColumnsNavigation`, one `IndexColumnEFCoreModel` per column; `Columns` orders by `Position`
- `IndexColumnEFCoreModel` — child of index; `Position` and the column
- `ColumnTypeEFCoreModel` — leaf; no navigation properties

**No built-in comparison:** every model defines `Equals`, `GetHashCode` and `ToString` as `throw new NotSupportedException()`, like the types in `Pure.Primitives`. Compare models by `Id.GuidValue`. The tests for these methods use `ComparableGuid`, `ComparableString`, `ComparableBool` and `ComparableNumber`, whose own methods do not throw, so that they fail if an override is removed.

**Multi-targeting:** net7.0, net8.0, net9.0, net10.0, net11.0. All records must remain AOT-compatible (`IsAotCompatible = true`).

**Package validation:** `EnablePackageValidation = true` with `PackageValidationBaselineVersion = 0.1.0-preview.0.2.0`. Removing or changing public members fails the pack; intentional breaking changes are listed in `CompatibilitySuppressions.xml`.

**Tests:** xunit project under `./src/Tests/`, targeting net11.0 only. `SqliteRoundTripTests` saves models to an in-memory SQLite database through a test-only mapping (`*Configuration`, `SchemaDbContext`) and loads them back; the mapping deliberately has no key or index on `Position`, so only the models restore the order. CI enforces 100% line coverage and 100% mutation score (dotnet-stryker).

**Publishing:** triggered by pushing a semver tag. The tag value becomes `PackageVersion`. Packages are published to both GitHub Packages and NuGet.org.

## Code Style

Enforced via `.editorconfig` and `dotnet format --verify-no-changes` in CI:

- No `var` — always use explicit types, even when the type is apparent.
- No expression-bodied methods or constructors.
- Accessibility modifiers required on all members (`dotnet_style_require_accessibility_modifiers = always`).
- Fields must be `readonly` where possible.
- Private fields use `_camelCase` prefix.

## Commit Messages

Do not mention Claude or AI assistance in commit messages.
