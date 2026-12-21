using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.RelationalModel.Abstractions;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

public sealed record SchemaEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();

        ISchemaRelationalModel model = new SchemaEFCoreModel(id, new String("public"));

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsName()
    {
        IString name = new String("public");

        ISchemaRelationalModel model = new SchemaEFCoreModel(new Guid(), name);

        Assert.Equal(name.TextValue, model.Name.TextValue);
    }

    [Fact]
    public void TablesReturnsTablesNavigation()
    {
        ICollection<TableEFCoreModel> tables =
        [
            new TableEFCoreModel(new Guid(), new Guid(), new String("users"), [], []),
        ];

        ISchemaRichRelationalModel model = new SchemaEFCoreModel(
            new Guid(),
            new String("public"),
            tables,
            []
        );

        Assert.Same(tables, model.Tables);
    }

    [Fact]
    public void ForeignKeysReturnsForeignKeysNavigation()
    {
        IEnumerable<ForeignKeyEFCoreModel> foreignKeys =
        [
            new ForeignKeyEFCoreModel(
                new Guid(),
                new Guid(),
                new Guid(),
                new TableEFCoreModel(
                    new Guid(),
                    new Guid(),
                    new String("orders"),
                    [],
                    []
                ),
                [],
                new Guid(),
                new TableEFCoreModel(new Guid(), new Guid(), new String("users"), [], []),
                []
            ),
        ];

        ISchemaRichRelationalModel model = new SchemaEFCoreModel(
            new Guid(),
            new String("public"),
            [],
            foreignKeys
        );

        Assert.Same(foreignKeys, model.ForeignKeys);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        SchemaEFCoreModel a = new SchemaEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );
        SchemaEFCoreModel b = new SchemaEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        SchemaEFCoreModel model = new SchemaEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        SchemaEFCoreModel model = new SchemaEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        SchemaEFCoreModel model = new SchemaEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
