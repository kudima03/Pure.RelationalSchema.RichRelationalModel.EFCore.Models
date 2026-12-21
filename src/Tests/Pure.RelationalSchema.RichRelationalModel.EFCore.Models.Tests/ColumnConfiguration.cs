using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// Neither the key nor an index includes Position, so the database returns the rows
/// in an order that does not follow it, and the model alone has to restore it.
/// </summary>
internal sealed record ColumnConfiguration : IEntityTypeConfiguration<ColumnEFCoreModel>
{
    public void Configure(EntityTypeBuilder<ColumnEFCoreModel> builder)
    {
        _ = builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever()
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasConversion(new StringTypeConverter())
            .HasMaxLength(64)
            .Metadata.SetValueComparer(new StringValueComparer());

        builder
            .Property(x => x.TableId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        builder
            .Property(x => x.Position)
            .IsRequired()
            .HasConversion(new IntTypeConverter())
            .Metadata.SetValueComparer(new NumberValueComparer<int>());

        builder
            .Property(x => x.TypeId)
            .IsRequired()
            .HasConversion(new GuidTypeConverter())
            .Metadata.SetValueComparer(new GuidValueComparer());

        _ = builder.HasOne(x => x.TypeNavigation).WithMany().HasForeignKey(x => x.TypeId);
    }
}
