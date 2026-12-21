using Pure.Primitives.Abstractions.Guid;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// Keeps the generated Equals, GetHashCode and ToString, unlike Pure.Primitives.
/// </summary>
internal sealed record ComparableGuid : IGuid
{
    public Guid GuidValue => Guid.Empty;
}
