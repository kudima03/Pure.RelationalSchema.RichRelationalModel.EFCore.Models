using Pure.Primitives.Abstractions.Number;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// Keeps the generated Equals, GetHashCode and ToString, unlike Pure.Primitives.
/// </summary>
internal sealed record ComparableNumber : INumber<int>
{
    public int NumberValue => 0;
}
