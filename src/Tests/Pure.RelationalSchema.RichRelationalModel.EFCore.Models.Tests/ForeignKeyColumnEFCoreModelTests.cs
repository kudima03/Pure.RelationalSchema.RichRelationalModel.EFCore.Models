using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Guid = Pure.Primitives.Guid.Guid;
using Int = Pure.Primitives.Number.Int;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record ForeignKeyColumnEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsForeignKeyId()
    {
        IGuid foreignKeyId = new Guid();

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            foreignKeyId,
            new Int(0),
            new Guid(),
            new Guid()
        );

        Assert.Equal(foreignKeyId.GuidValue, model.ForeignKeyId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsPosition()
    {
        INumber<int> position = new Int(2);

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new Guid(),
            position,
            new Guid(),
            new Guid()
        );

        Assert.Equal(position.NumberValue, model.Position.NumberValue);
    }

    [Fact]
    public void ConstructorAssignsReferencingColumnId()
    {
        IGuid referencingColumnId = new Guid();

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new Guid(),
            new Int(0),
            referencingColumnId,
            new Guid()
        );

        Assert.Equal(referencingColumnId.GuidValue, model.ReferencingColumnId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsReferencedColumnId()
    {
        IGuid referencedColumnId = new Guid();

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new Guid(),
            new Int(0),
            new Guid(),
            referencedColumnId
        );

        Assert.Equal(referencedColumnId.GuidValue, model.ReferencedColumnId.GuidValue);
    }

    [Fact]
    public void ReferencingColumnNavigationReturnsReferencingColumnNavigation()
    {
        ColumnEFCoreModel column = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("id"),
            new Guid()
        );
        ColumnEFCoreModel other = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("id"),
            new Guid()
        );

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new Guid(),
            new Int(0),
            column.Id,
            column,
            other.Id,
            other
        );

        Assert.Same(column, model.ReferencingColumnNavigation);
    }

    [Fact]
    public void ReferencedColumnNavigationReturnsReferencedColumnNavigation()
    {
        ColumnEFCoreModel column = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("id"),
            new Guid()
        );
        ColumnEFCoreModel other = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("id"),
            new Guid()
        );

        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new Guid(),
            new Int(0),
            other.Id,
            other,
            column.Id,
            column
        );

        Assert.Same(column, model.ReferencedColumnNavigation);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        ForeignKeyColumnEFCoreModel a = new ForeignKeyColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid(),
            new ComparableGuid()
        );
        ForeignKeyColumnEFCoreModel b = new ForeignKeyColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        ForeignKeyColumnEFCoreModel model = new ForeignKeyColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableGuid(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
