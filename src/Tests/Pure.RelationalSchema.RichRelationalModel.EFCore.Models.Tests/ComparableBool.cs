using Pure.Primitives.Abstractions.Bool;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// Keeps the generated Equals, GetHashCode and ToString, unlike Pure.Primitives.
/// </summary>
internal sealed record ComparableBool : IBool
{
    public bool BoolValue => true;
}
