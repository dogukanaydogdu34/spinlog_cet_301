using Spinlog.Models;
using SQLite;

namespace Spinlog.Services;

public class SqliteAlbumRepository : IAlbumRepository
{
    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteAlbumRepository(string databasePath) => _databasePath = databasePath;

    public async Task<IReadOnlyList<Album>> GetAllAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Album>()
            .OrderByDescending(a => a.AddedAtUtc)
            .ThenByDescending(a => a.Id)
            .ToListAsync();
    }

    public async Task AddAsync(Album album)
    {
        var db = await ConnectAsync();
        await db.InsertAsync(album);
    }

    public async Task DeleteAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Album>(id);
    }

    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;

        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;

            var connection = new SQLiteAsyncConnection(_databasePath);
            await connection.CreateTableAsync<Album>();
            _connection = connection;
            return _connection;
        }
        finally
        {
            _gate.Release();
        }
    }
}
