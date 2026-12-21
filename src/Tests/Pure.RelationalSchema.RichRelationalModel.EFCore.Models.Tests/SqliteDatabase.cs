using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Tests;

/// <summary>
/// An in-memory SQLite database that lives as long as this instance.
/// </summary>
internal sealed class SqliteDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        using SchemaDbContext context = Context();
        _ = context.Database.EnsureCreated();
    }

    public SchemaDbContext Context()
    {
        return new SchemaDbContext(
            new DbContextOptionsBuilder<SchemaDbContext>().UseSqlite(_connection).Options
        );
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
