using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models;

public sealed record IndexColumnEFCoreModel
{
    public IndexColumnEFCoreModel(IGuid indexId, INumber<int> position, IGuid columnId)
        : this(indexId, position, columnId, null!) { }

    public IndexColumnEFCoreModel(
        IGuid indexId,
        INumber<int> position,
        IGuid columnId,
        ColumnEFCoreModel columnNavigation
    )
    {
        IndexId = indexId;
        Position = position;
        ColumnId = columnId;
        ColumnNavigation = columnNavigation;
    }

    public IGuid IndexId { get; }

    public INumber<int> Position { get; }

    public IGuid ColumnId { get; }

    public ColumnEFCoreModel ColumnNavigation { get; }

    public bool Equals(IndexColumnEFCoreModel? other)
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
