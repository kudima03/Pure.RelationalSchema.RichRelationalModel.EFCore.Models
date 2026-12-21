using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models;

public sealed record ForeignKeyColumnEFCoreModel
{
    public ForeignKeyColumnEFCoreModel(
        IGuid foreignKeyId,
        INumber<int> position,
        IGuid referencingColumnId,
        IGuid referencedColumnId
    )
        : this(
            foreignKeyId,
            position,
            referencingColumnId,
            null!,
            referencedColumnId,
            null!
        )
    { }

    public ForeignKeyColumnEFCoreModel(
        IGuid foreignKeyId,
        INumber<int> position,
        IGuid referencingColumnId,
        ColumnEFCoreModel referencingColumnNavigation,
        IGuid referencedColumnId,
        ColumnEFCoreModel referencedColumnNavigation
    )
    {
        ForeignKeyId = foreignKeyId;
        Position = position;
        ReferencingColumnId = referencingColumnId;
        ReferencingColumnNavigation = referencingColumnNavigation;
        ReferencedColumnId = referencedColumnId;
        ReferencedColumnNavigation = referencedColumnNavigation;
    }

    public IGuid ForeignKeyId { get; }

    public INumber<int> Position { get; }

    public IGuid ReferencingColumnId { get; }

    public ColumnEFCoreModel ReferencingColumnNavigation { get; }

    public IGuid ReferencedColumnId { get; }

    public ColumnEFCoreModel ReferencedColumnNavigation { get; }

    public bool Equals(ForeignKeyColumnEFCoreModel? other)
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
