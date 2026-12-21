using Microsoft.EntityFrameworkCore;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

internal sealed class SchemaDbContext(DbContextOptions<SchemaDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfiguration(new ColumnTypeConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ColumnConfiguration());
        _ = modelBuilder.ApplyConfiguration(new IndexColumnConfiguration());
        _ = modelBuilder.ApplyConfiguration(new IndexConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ForeignKeyColumnConfiguration());
        _ = modelBuilder.ApplyConfiguration(new ForeignKeyConfiguration());
        _ = modelBuilder.ApplyConfiguration(new TableConfiguration());
        _ = modelBuilder.ApplyConfiguration(new SchemaConfiguration());
    }
}
