using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Guid;
using Pure.RelationalSchema.RelationalModel.Abstractions;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;
using Guid = Pure.Primitives.Guid.Guid;
using Int = Pure.Primitives.Number.Int;
using String = Pure.Primitives.String.String;
using True = Pure.Primitives.Bool.True;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record IndexEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();

        IIndexRelationalModel model = new IndexEFCoreModel(id, new Guid(), new True());

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsTableId()
    {
        IGuid tableId = new Guid();

        IIndexRelationalModel model = new IndexEFCoreModel(
            new Guid(),
            tableId,
            new True()
        );

        Assert.Equal(tableId.GuidValue, model.TableId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsIsUnique()
    {
        IBool isUnique = new True();

        IIndexRelationalModel model = new IndexEFCoreModel(
            new Guid(),
            new Guid(),
            isUnique
        );

        Assert.Equal(isUnique.BoolValue, model.IsUnique.BoolValue);
    }

    [Fact]
    public void ColumnsNavigationReturnsColumnsNavigation()
    {
        ICollection<IndexColumnEFCoreModel> columns = [];

        IndexEFCoreModel model = new IndexEFCoreModel(
            new Guid(),
            new Guid(),
            new True(),
            columns
        );

        Assert.Same(columns, model.ColumnsNavigation);
    }

    [Fact]
    public void ColumnsFollowPosition()
    {
        IGuid id = new Guid();

        IIndexRichRelationalModel model = new IndexEFCoreModel(
            id,
            new Guid(),
            new True(),
            [
                IndexColumn(id, "created_at", 1),
                IndexColumn(id, "name", 2),
                IndexColumn(id, "tenant_id", 0),
            ]
        );

        Assert.Equal(
            ["tenant_id", "created_at", "name"],
            model.Columns.Select(column => column.Name.TextValue)
        );
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        IndexEFCoreModel a = new IndexEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableBool()
        );
        IndexEFCoreModel b = new IndexEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableBool()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        IndexEFCoreModel model = new IndexEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableBool()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        IndexEFCoreModel model = new IndexEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableBool()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        IndexEFCoreModel model = new IndexEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableBool()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }

    private static IndexColumnEFCoreModel IndexColumn(
        IGuid indexId,
        string name,
        int position
    )
    {
        ColumnEFCoreModel column = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String(name),
            new Guid()
        );
        return new IndexColumnEFCoreModel(indexId, new Int(position), column.Id, column);
    }
}
