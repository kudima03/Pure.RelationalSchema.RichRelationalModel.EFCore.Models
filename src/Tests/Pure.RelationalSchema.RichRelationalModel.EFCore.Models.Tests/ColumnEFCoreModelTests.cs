using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.RelationalModel.Abstractions;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;
using Guid = Pure.Primitives.Guid.Guid;
using Int = Pure.Primitives.Number.Int;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record ColumnEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();

        IColumnRelationalModel model = new ColumnEFCoreModel(
            id,
            new Guid(),
            new Int(0),
            new String("column_name"),
            new Guid()
        );

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsTableId()
    {
        IGuid tableId = new Guid();

        IColumnRelationalModel model = new ColumnEFCoreModel(
            new Guid(),
            tableId,
            new Int(0),
            new String("column_name"),
            new Guid()
        );

        Assert.Equal(tableId.GuidValue, model.TableId.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsPosition()
    {
        INumber<int> position = new Int(3);

        ColumnEFCoreModel model = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            position,
            new String("column_name"),
            new Guid()
        );

        Assert.Equal(position.NumberValue, model.Position.NumberValue);
    }

    [Fact]
    public void ConstructorAssignsName()
    {
        IString name = new String("column_name");

        IColumnRelationalModel model = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            name,
            new Guid()
        );

        Assert.Equal(name.TextValue, model.Name.TextValue);
    }

    [Fact]
    public void ConstructorAssignsTypeId()
    {
        IGuid typeId = new Guid();

        IColumnRelationalModel model = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("column_name"),
            typeId
        );

        Assert.Equal(typeId.GuidValue, model.TypeId.GuidValue);
    }

    [Fact]
    public void TypeReturnsTypeNavigation()
    {
        ColumnTypeEFCoreModel typeNavigation = new ColumnTypeEFCoreModel(
            new Guid(),
            new String("int")
        );

        IColumnRichRelationalModel model = new ColumnEFCoreModel(
            new Guid(),
            new Guid(),
            new Int(0),
            new String("column_name"),
            new Guid(),
            typeNavigation
        );

        Assert.Same(typeNavigation, model.Type);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        ColumnEFCoreModel a = new ColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableString(),
            new ComparableGuid()
        );
        ColumnEFCoreModel b = new ColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableString(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        ColumnEFCoreModel model = new ColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableString(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        ColumnEFCoreModel model = new ColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableString(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        ColumnEFCoreModel model = new ColumnEFCoreModel(
            new ComparableGuid(),
            new ComparableGuid(),
            new ComparableNumber(),
            new ComparableString(),
            new ComparableGuid()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
