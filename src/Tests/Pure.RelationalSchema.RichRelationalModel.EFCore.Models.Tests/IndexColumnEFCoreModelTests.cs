using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Guid = Pure.Primitives.Guid.Guid;
using Int = Pure.Primitives.Number.Int;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record IndexColumnEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsIndexId()
    {
        IGuid indexId = new Guid();

        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            indexId,
            new Int(0),
            new Guid()
        );

        Assert.Equal(indexId.GuidValue, model.IndexId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsPosition()
    {
        INumber<int> position = new Int(2);

        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new Guid(),
            position,
            new Guid()
        );

        Assert.Equal(position.NumberValue, model.Position.NumberValue);
    }

    [Fact]
    public void ConstructorAssignsColumnId()
    {
        IGuid columnId = new Guid();

        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new Guid(),
            new Int(0),
            columnId
        );

        Assert.Equal(columnId.GuidValue, model.ColumnId.GuidValue);
    }

    [Fact]
    public void ColumnNavigationReturnsColumnNavigation()
    {
        ColumnEFCoreModel column = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("id"),
            new Guid()
        );

        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new Guid(),
            new Int(0),
            column.Id,
            column
        );

        Assert.Same(column, model.ColumnNavigation);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        IndexColumnEFCoreModel a = new IndexColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid()
        );
        IndexColumnEFCoreModel b = new IndexColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        IndexColumnEFCoreModel model = new IndexColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
