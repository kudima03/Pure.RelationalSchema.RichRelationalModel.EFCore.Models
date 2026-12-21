using Pure.Primitives.Abstractions.Guid;
using Pure.RelationalSchema.RelationalModel.Abstractions;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record ForeignKeyEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();

        IForeignKeyRelationalModel model = new ForeignKeyEFCoreModel(
            id,
            new Guid(),
            new Guid(),
            new Guid()
        );

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsSchemaId()
    {
        IGuid schemaId = new Guid();

        IForeignKeyRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            schemaId,
            new Guid(),
            new Guid()
        );

        Assert.Equal(schemaId.GuidValue, model.SchemaId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsReferencingTableId()
    {
        IGuid referencingTableId = new Guid();

        IForeignKeyRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            referencingTableId,
            new Guid()
        );

        Assert.Equal(referencingTableId.GuidValue, model.ReferencingTableId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsReferencedTableId()
    {
        IGuid referencedTableId = new Guid();

        IForeignKeyRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            new Guid(),
            referencedTableId
        );

        Assert.Equal(referencedTableId.GuidValue, model.ReferencedTableId.GuidValue);
    }

    [Fact]
    public void ReferencingTableReturnsReferencingTableNavigation()
    {
        TableEFCoreModel referencingTable = new TableEFCoreModel(
            new Guid(),
            new Guid(),
            new String("orders"),
            [],
            []
        );

        IForeignKeyRichRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            new Guid(),
            referencingTable,
            [],
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("users"), [], []),
            []
        );

        Assert.Same(referencingTable, model.ReferencingTable);
    }

    [Fact]
    public void ReferencedTableReturnsReferencedTableNavigation()
    {
        TableEFCoreModel referencedTable = new TableEFCoreModel(
            new Guid(),
            new Guid(),
            new String("users"),
            [],
            []
        );

        IForeignKeyRichRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("orders"), [], []),
            [],
            new Guid(),
            referencedTable,
            []
        );

        Assert.Same(referencedTable, model.ReferencedTable);
    }

    [Fact]
    public void ReferencingColumnsReturnsReferencingColumnsNavigation()
    {
        ICollection<ColumnEFCoreModel> referencingColumns =
        [
            new ColumnEFCoreModel(
                new Guid(),
                new Guid(),
                new String("user_id"),
                new Guid(),
                new ColumnTypeEFCoreModel(new Guid(), new String("int"))
            ),
        ];

        IForeignKeyRichRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("orders"), [], []),
            referencingColumns,
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("users"), [], []),
            []
        );

        Assert.Same(referencingColumns, model.ReferencingColumns);
    }

    [Fact]
    public void ReferencedColumnsReturnsReferencedColumnsNavigation()
    {
        ICollection<ColumnEFCoreModel> referencedColumns =
        [
            new ColumnEFCoreModel(
                new Guid(),
                new Guid(),
                new String("id"),
                new Guid(),
                new ColumnTypeEFCoreModel(new Guid(), new String("int"))
            ),
        ];

        IForeignKeyRichRelationalModel model = new ForeignKeyEFCoreModel(
            new Guid(),
            new Guid(),
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("orders"), [], []),
            [],
            new Guid(),
            new TableEFCoreModel(new Guid(), new Guid(), new String("users"), [], []),
            referencedColumns
        );

        Assert.Same(referencedColumns, model.ReferencedColumns);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        ForeignKeyEFCoreModel a = new ForeignKeyEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid()
        );
        ForeignKeyEFCoreModel b = new ForeignKeyEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        ForeignKeyEFCoreModel model = new ForeignKeyEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        ForeignKeyEFCoreModel model = new ForeignKeyEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        ForeignKeyEFCoreModel model = new ForeignKeyEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
