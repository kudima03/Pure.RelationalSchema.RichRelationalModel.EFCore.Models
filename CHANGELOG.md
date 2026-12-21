# Changelog

All notable changes to Pure.RelationalSchema.RichRelationalModel.EFCore.Models are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] — 2026-12-21

### Added

- `IndexColumnEFCoreModel`: one column of an index, with `IndexId`, `Position`,
  `ColumnId` and `ColumnNavigation`.
- `ForeignKeyColumnEFCoreModel`: one column pair of a foreign key, with
  `ForeignKeyId`, `Position`, `ReferencingColumnId`, `ReferencingColumnNavigation`,
  `ReferencedColumnId` and `ReferencedColumnNavigation`. A pair is a single row, so
  it can no longer be split.

### Changed

- **Breaking:** `ColumnEFCoreModel` has a `Position` (`INumber<int>`) within its
  table, and both constructors take it after `tableId`. `TableEFCoreModel.Columns`
  now returns the columns ordered by `Position`. Previously they came back in
  whatever order EF Core loaded them. The columns table needs a new column, so this
  needs a database migration.
- **Breaking:** `IndexEFCoreModel.ColumnsNavigation` is now an
  `ICollection<IndexColumnEFCoreModel>` instead of a many-to-many
  `ICollection<ColumnEFCoreModel>`, and `Columns` returns the columns ordered by
  `Position`. Previously the order of a composite index was lost, so `(a, b)` could
  come back as `(b, a)`. The new entity replaces the many-to-many join table, so
  this needs a database migration.
- **Breaking:** `ForeignKeyEFCoreModel` replaces `ReferencingColumnsNavigation` and
  `ReferencedColumnsNavigation` with one `ColumnsNavigation`
  (`ICollection<ForeignKeyColumnEFCoreModel>`), and the constructor with
  navigations takes it as its last argument. `ReferencingColumns` and
  `ReferencedColumns` are both read from these rows, ordered by `Position`.
  Previously the two lists were stored and loaded separately, so after a round trip
  `(customer_id, region_id) -> (id, region)` could come back as
  `(customer_id, region_id) -> (region, id)`. The new entity replaces both
  many-to-many join tables, so this needs a database migration.
- **Breaking:** `Equals`, `GetHashCode` and `ToString` now throw
  `NotSupportedException` on every model, whatever primitives it holds. Previously
  the generated versions called the same methods of the primitives, so the result
  depended on them: with `Pure.Primitives` 4.0.0 comparing two different models
  already threw, and with earlier versions two models holding equal values compared
  as different. Compare the `Id` values instead, e.g.
  `a.Id.GuidValue == b.Id.GuidValue`. This also affects:
  - `==` and `!=` between two different instances of the same model type.
  - `x == null` on a non-null model: use `x is null` instead.
  - APIs that call these methods internally, such as `List<T>.Contains`,
    `HashSet<T>` and dictionaries keyed by a model.
  - Adding a model to an EF Core context when one of its navigation collections is
    read-only, such as an array or a collection expression passed as
    `foreignKeysNavigation`: EF Core then calls `Equals`. Pass a `List<T>` instead.

## [0.1.0-preview.0.2.0] — 2026-11-11

### Added

- Support for `net11.0`. The models now target `net7.0`, `net8.0`, `net9.0`,
  `net10.0`, and `net11.0`.

### Changed

- Updated `Pure.RelationalSchema.RichRelationalModel.Abstractions` to
  `0.1.0-preview.0.2.0`.
- The README is now packed into the NuGet package.
- Assembly versions are now derived from the release tag.
- Releases are published to NuGet using trusted publishing.

---

## [0.1.0-preview.0.1.0] — 2026-04-30

### Added

Entity Framework Core-friendly implementations of the rich relational model
abstractions, each exposing navigation collections/records alongside the
interface-required members:

- **`SchemaEFCoreModel`** — implements `ISchemaRichRelationalModel`, with
  `TablesNavigation` (`ICollection<TableEFCoreModel>`) and
  `ForeignKeysNavigation` (`IEnumerable<ForeignKeyEFCoreModel>`) backing the
  `Tables` and `ForeignKeys` members.
- **`TableEFCoreModel`** — implements `ITableRichRelationalModel`, with
  `ColumnsNavigation` and `IndexesNavigation` collections backing `Columns`
  and `Indexes`.
- **`ColumnEFCoreModel`** — implements `IColumnRichRelationalModel`, with a
  `TypeNavigation` (`ColumnTypeEFCoreModel`) backing `Type`.
- **`ColumnTypeEFCoreModel`** — implements `IColumnTypeRichRelationalModel`.
- **`IndexEFCoreModel`** — implements `IIndexRichRelationalModel`, with a
  `ColumnsNavigation` collection backing `Columns`.
- **`ForeignKeyEFCoreModel`** — implements `IForeignKeyRichRelationalModel`,
  with `ReferencingTableNavigation`/`ReferencedTableNavigation`
  (`TableEFCoreModel`) and `ReferencingColumnsNavigation`/
  `ReferencedColumnsNavigation` (`ICollection<ColumnEFCoreModel>`) backing
  the corresponding table and column members.

All models target `net7.0`, `net8.0`, `net9.0`, and `net10.0`, and depend on
`Pure.RelationalSchema.RichRelationalModel.Abstractions`.
