using Pure.Primitives.Abstractions.Guid;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models;

public sealed record ForeignKeyEFCoreModel : IForeignKeyRichRelationalModel
{
    public ForeignKeyEFCoreModel(
        IGuid id,
        IGuid schemaId,
        IGuid referencingTableId,
        IGuid referencedTableId
    )
        : this(
            id,
            schemaId,
            referencingTableId,
            null!,
            referencedTableId,
            null!,
            null!
        )
    { }

    public ForeignKeyEFCoreModel(
        IGuid id,
        IGuid schemaId,
        IGuid referencingTableId,
        TableEFCoreModel referencingTableNavigation,
        IGuid referencedTableId,
        TableEFCoreModel referencedTableNavigation,
        ICollection<ForeignKeyColumnEFCoreModel> columnsNavigation
    )
    {
        Id = id;
        SchemaId = schemaId;
        ReferencingTableId = referencingTableId;
        ReferencingTableNavigation = referencingTableNavigation;
        ReferencedTableId = referencedTableId;
        ReferencedTableNavigation = referencedTableNavigation;
        ColumnsNavigation = columnsNavigation;
    }

    public IGuid Id { get; }

    public IGuid SchemaId { get; }

    public IGuid ReferencingTableId { get; }

    public ITable ReferencingTable => ReferencingTableNavigation;

    public TableEFCoreModel ReferencingTableNavigation { get; }

    public IEnumerable<IColumn> ReferencingColumns =>
        ColumnsNavigation
            .OrderBy(pair => pair.Position.NumberValue)
            .Select(pair => pair.ReferencingColumnNavigation);

    public IGuid ReferencedTableId { get; }

    public ITable ReferencedTable => ReferencedTableNavigation;

    public TableEFCoreModel ReferencedTableNavigation { get; }

    public IEnumerable<IColumn> ReferencedColumns =>
        ColumnsNavigation
            .OrderBy(pair => pair.Position.NumberValue)
            .Select(pair => pair.ReferencedColumnNavigation);

    public ICollection<ForeignKeyColumnEFCoreModel> ColumnsNavigation { get; }

    public bool Equals(ForeignKeyEFCoreModel? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
