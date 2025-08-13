using System.Data.Common;
using LendingLibraryInterview.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LendingLibraryInterview.Tests.tests.Services;
public abstract class InMemoryDatabaseTestsBase
{
    private readonly DbConnection _connection;
    private readonly DbContextOptions<SQLiteDbContext> _options;
    protected SQLiteDbContext BuildContext() => new SQLiteDbContext(_options);
    public void Dispose() => _connection.Dispose();

    protected InMemoryDatabaseTestsBase()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<SQLiteDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new SQLiteDbContext(_options);

        context.Database.Migrate();
        
    }
}
