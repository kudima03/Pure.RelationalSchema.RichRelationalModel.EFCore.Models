using Microsoft.EntityFrameworkCore;
using Pure.Primitives.Abstractions.Guid;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;
using False = Pure.Primitives.Bool.False;
using Guid = Pure.Primitives.Guid.Guid;
using Int = Pure.Primitives.Number.Int;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// Saves models to SQLite and loads them in a new context. SQLite returns the rows
/// in the order of their random keys, so without Position a run loses the order of
/// two columns in about half of the cases; each test repeats its scenario so that
/// a lost order always shows.
/// </summary>
public sealed record SqliteRoundTripTests
{
    private const int Runs = 100;

    [Fact]
    public void TableColumnsKeepPosition()
    {
        string[] names =
        [
            "updated_at",
            "tenant_id",
            "name",
            "id",
            "b",
            "created_at",
            "a",
            "z",
        ];

        Assert.All(
            Enumerable.Range(0, Runs),
            _ =>
            {
                using SqliteDatabase database = new SqliteDatabase();
                IGuid schemaId = new Guid();
                IGuid tableId = new Guid();
                ColumnTypeEFCoreModel type = ColumnType();
                Save(
                    database,
                    new SchemaEFCoreModel(
                        schemaId,
                        new String("public"),
                        [
                            new TableEFCoreModel(
                                tableId,
                                schemaId,
                                new String("orders"),
                                [
                                    .. names
                                        .Select(
                                            (name, position) =>
                                                Column(tableId, name, position, type)
                                        )
                                        .Reverse(),
                                ],
                                []
                            ),
                        ],
                        []
                    )
                );

                using SchemaDbContext context = database.Context();
                ITable stored = context
                    .Set<TableEFCoreModel>()
                    .Include(x => x.ColumnsNavigation)
                    .Single();

                Assert.Equal(names, Names(stored.Columns));
            }
        );
    }

    [Fact]
    public void IndexesOnSameColumnsKeepTheirOwnOrder()
    {
        Assert.All(
            Enumerable.Range(0, Runs),
            _ =>
            {
                using SqliteDatabase database = new SqliteDatabase();
                IGuid schemaId = new Guid();
                IGuid tableId = new Guid();
                ColumnTypeEFCoreModel type = ColumnType();
                ColumnEFCoreModel a = Column(tableId, "a", 0, type);
                ColumnEFCoreModel b = Column(tableId, "b", 1, type);
                IGuid forwardId = new Guid();
                IGuid backwardId = new Guid();
                Save(
                    database,
                    new SchemaEFCoreModel(
                        schemaId,
                        new String("public"),
                        [
                            new TableEFCoreModel(
                                tableId,
                                schemaId,
                                new String("orders"),
                                [b, a],
                                [
                                    new IndexEFCoreModel(
                                        forwardId,
                                        tableId,
                                        new False(),
                                        [
                                            IndexColumn(forwardId, 1, b),
                                            IndexColumn(forwardId, 0, a),
                                        ]
                                    ),
                                    new IndexEFCoreModel(
                                        backwardId,
                                        tableId,
                                        new False(),
                                        [
                                            IndexColumn(backwardId, 1, a),
                                            IndexColumn(backwardId, 0, b),
                                        ]
                                    ),
                                ]
                            ),
                        ],
                        []
                    )
                );

                using SchemaDbContext context = database.Context();
                IReadOnlyList<IndexEFCoreModel> stored =
                [
                    .. context
                        .Set<IndexEFCoreModel>()
                        .Include(x => x.ColumnsNavigation)
                        .ThenInclude(x => x.ColumnNavigation),
                ];

                Assert.Equal(2, stored.Count);
                Assert.Equal(["a", "b"], Names(Index(stored, forwardId).Columns));
                Assert.Equal(["b", "a"], Names(Index(stored, backwardId).Columns));
            }
        );
    }

    [Fact]
    public void ForeignKeysKeepColumnPairs()
    {
        Assert.All(
            Enumerable.Range(0, Runs),
            _ =>
            {
                using SqliteDatabase database = new SqliteDatabase();
                IGuid schemaId = new Guid();
                IGuid parentId = new Guid();
                IGuid childId = new Guid();
                ColumnTypeEFCoreModel type = ColumnType();
                ColumnEFCoreModel tenant = Column(parentId, "tenant", 0, type);
                ColumnEFCoreModel region = Column(parentId, "region", 1, type);
                ColumnEFCoreModel id = Column(parentId, "id", 2, type);
                ColumnEFCoreModel tenantId = Column(childId, "tenant_id", 0, type);
                ColumnEFCoreModel regionId = Column(childId, "region_id", 1, type);
                ColumnEFCoreModel customerId = Column(childId, "customer_id", 2, type);
                TableEFCoreModel parent = new TableEFCoreModel(
                    parentId,
                    schemaId,
                    new String("customers"),
                    [tenant, region, id],
                    []
                );
                TableEFCoreModel child = new TableEFCoreModel(
                    childId,
                    schemaId,
                    new String("orders"),
                    [tenantId, regionId, customerId],
                    []
                );
                IGuid twoPairsId = new Guid();
                IGuid threePairsId = new Guid();
                // A List, because EF Core calls Equals on a read-only collection.
                List<ForeignKeyEFCoreModel> foreignKeys =
                [
                    ForeignKey(
                        twoPairsId,
                        schemaId,
                        child,
                        parent,
                        [
                            ForeignKeyColumn(twoPairsId, 1, regionId, region),
                            ForeignKeyColumn(twoPairsId, 0, customerId, id),
                        ]
                    ),
                    ForeignKey(
                        threePairsId,
                        schemaId,
                        child,
                        parent,
                        [
                            ForeignKeyColumn(threePairsId, 2, tenantId, tenant),
                            ForeignKeyColumn(threePairsId, 1, regionId, region),
                            ForeignKeyColumn(threePairsId, 0, customerId, id),
                        ]
                    ),
                ];
                Save(
                    database,
                    new SchemaEFCoreModel(
                        schemaId,
                        new String("public"),
                        [parent, child],
                        foreignKeys
                    )
                );

                using SchemaDbContext context = database.Context();
                IReadOnlyList<ForeignKeyEFCoreModel> stored =
                [
                    .. context
                        .Set<ForeignKeyEFCoreModel>()
                        .Include(x => x.ColumnsNavigation)
                        .ThenInclude(x => x.ReferencingColumnNavigation)
                        .Include(x => x.ColumnsNavigation)
                        .ThenInclude(x => x.ReferencedColumnNavigation),
                ];

                Assert.Equal(
                    ["customer_id->id", "region_id->region"],
                    Pairs(ForeignKey(stored, twoPairsId))
                );
                Assert.Equal(
                    ["customer_id->id", "region_id->region", "tenant_id->tenant"],
                    Pairs(ForeignKey(stored, threePairsId))
                );
            }
        );
    }

    private static void Save(SqliteDatabase database, SchemaEFCoreModel schema)
    {
        using SchemaDbContext context = database.Context();
        _ = context.Add(schema);
        _ = context.SaveChanges();
    }

    private static ColumnTypeEFCoreModel ColumnType()
    {
        return new ColumnTypeEFCoreModel(new Guid(), new String("int"));
    }

    private static ColumnEFCoreModel Column(
        IGuid tableId,
        string name,
        int position,
        ColumnTypeEFCoreModel type
    )
    {
        return new ColumnEFCoreModel(
            new Guid(),
            tableId,
            new Int(position),
            new String(name),
            type.Id,
            type
        );
    }

    private static IndexColumnEFCoreModel IndexColumn(
        IGuid indexId,
        int position,
        ColumnEFCoreModel column
    )
    {
        return new IndexColumnEFCoreModel(indexId, new Int(position), column.Id, column);
    }

    private static ForeignKeyEFCoreModel ForeignKey(
        IGuid id,
        IGuid schemaId,
        TableEFCoreModel referencing,
        TableEFCoreModel referenced,
        ICollection<ForeignKeyColumnEFCoreModel> columns
    )
    {
        return new ForeignKeyEFCoreModel(
            id,
            schemaId,
            referencing.Id,
            referencing,
            referenced.Id,
            referenced,
            columns
        );
    }

    private static ForeignKeyColumnEFCoreModel ForeignKeyColumn(
        IGuid foreignKeyId,
        int position,
        ColumnEFCoreModel referencing,
        ColumnEFCoreModel referenced
    )
    {
        return new ForeignKeyColumnEFCoreModel(
            foreignKeyId,
            new Int(position),
            referencing.Id,
            referencing,
            referenced.Id,
            referenced
        );
    }

    private static IndexEFCoreModel Index(IEnumerable<IndexEFCoreModel> indexes, IGuid id)
    {
        return indexes.Single(index => index.Id.GuidValue == id.GuidValue);
    }

    private static ForeignKeyEFCoreModel ForeignKey(
        IEnumerable<ForeignKeyEFCoreModel> foreignKeys,
        IGuid id
    )
    {
        return foreignKeys.Single(foreignKey => foreignKey.Id.GuidValue == id.GuidValue);
    }

    private static IEnumerable<string> Names(IEnumerable<IColumn> columns)
    {
        return columns.Select(column => column.Name.TextValue);
    }

    private static IEnumerable<string> Pairs(IForeignKey foreignKey)
    {
        return foreignKey.ReferencingColumns.Zip(
            foreignKey.ReferencedColumns,
            (referencing, referenced) =>
                $"{referencing.Name.TextValue}->{referenced.Name.TextValue}"
        );
    }
}
