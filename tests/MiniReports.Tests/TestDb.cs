using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;

namespace MiniReports.Tests;

/// <summary>A real SQLite database in memory. Lives as long as the open connection.</summary>
public sealed class TestDb : IDisposable
{
    public static readonly DateOnly Today = new(2026, 11, 26);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <summary>The open connection, for code that configures its own DbContext (e.g. the MCP server).</summary>
    public SqliteConnection Connection => _connection;

    public TestDb(bool seed = true)
    {
        _connection.Open();
        using var db = CreateContext();
        if (seed)
            MiniReportsDatabase.EnsureReady(db, Today);
        else
            db.Database.EnsureCreated();
    }

    public MiniReportsDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<MiniReportsDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
