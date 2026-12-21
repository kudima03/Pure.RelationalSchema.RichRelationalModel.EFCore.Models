using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Guid;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.RichRelationalModel.Abstractions;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models;

public sealed record IndexEFCoreModel : IIndexRichRelationalModel
{
    public IndexEFCoreModel(IGuid id, IGuid tableId, IBool isUnique)
        : this(id, tableId, isUnique, null!) { }

    public IndexEFCoreModel(
        IGuid id,
        IGuid tableId,
        IBool isUnique,
        ICollection<IndexColumnEFCoreModel> columnsNavigation
    )
    {
        Id = id;
        TableId = tableId;
        IsUnique = isUnique;
        ColumnsNavigation = columnsNavigation;
    }

    public IGuid Id { get; }

    public IGuid TableId { get; }

    public IBool IsUnique { get; }

    public IEnumerable<IColumn> Columns =>
        ColumnsNavigation
            .OrderBy(column => column.Position.NumberValue)
            .Select(column => column.ColumnNavigation);

    public ICollection<IndexColumnEFCoreModel> ColumnsNavigation { get; }

    public bool Equals(IndexEFCoreModel? other)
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
