using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.RelationalModel.Abstractions;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record ColumnTypeEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();
        IString name = new String("varchar");

        IColumnTypeRelationalModel model = new ColumnTypeEFCoreModel(id, name);

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsName()
    {
        IGuid id = new Guid();
        IString name = new String("varchar");

        IColumnTypeRelationalModel model = new ColumnTypeEFCoreModel(id, name);

        Assert.Equal(name.TextValue, model.Name.TextValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        ColumnTypeEFCoreModel a = new ColumnTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );
        ColumnTypeEFCoreModel b = new ColumnTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        ColumnTypeEFCoreModel model = new ColumnTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        ColumnTypeEFCoreModel model = new ColumnTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        ColumnTypeEFCoreModel model = new ColumnTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
