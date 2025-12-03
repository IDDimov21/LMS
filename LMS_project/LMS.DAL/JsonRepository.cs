using System.Text.Json;
using Microsoft.Data.Sqlite;
using LMS.Models;

namespace LMS.DAL;

public abstract class JsonRepository<T> : IRepository<T> where T : class
{
    private readonly string _connectionString;
    private readonly string _tableName;
    private List<T>? _entities;
    private readonly JsonSerializerOptions _jsonOptions;

    protected JsonRepository(string fileName)
    {
        // Keep using the Data folder, but now store a SQLite database instead of raw JSON files.
        var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDirectory);

        var dbPath = Path.Combine(dataDirectory, "lms.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath
        }.ToString();

        // Use the original JSON file name (e.g. "users.json") to derive a table name ("users").
        _tableName = Path.GetFileNameWithoutExtension(fileName) ?? typeof(T).Name;

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        EnsureTableExists();
    }

    /// <summary>
    /// Each entity type must expose an integer Id.
    /// </summary>
    protected abstract int GetId(T entity);

    /// <summary>
    /// Set the Id on an entity (used when inserting new rows).
    /// </summary>
    protected abstract void SetId(T entity, int id);

    private void EnsureTableExists()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // Very simple schema: Id + Json payload. Id is still visible to the rest of the app.
        var commandText = $"""
            CREATE TABLE IF NOT EXISTS [{_tableName}] (
                Id   INTEGER PRIMARY KEY,
                Json TEXT NOT NULL
            );
        """;

        using var command = connection.CreateCommand();
        command.CommandText = commandText;
        command.ExecuteNonQuery();
    }

    private async Task EnsureLoadedAsync()
    {
        if (_entities is not null)
            return;

        var list = new List<T>();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var commandText = $"""
            SELECT Id, Json
            FROM [{_tableName}];
        """;

        await using var command = connection.CreateCommand();
        command.CommandText = commandText;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            var json = reader.GetString(1);

            var entity = JsonSerializer.Deserialize<T>(json, _jsonOptions);
            if (entity is null)
                continue;

            // Make sure the in-memory entity's Id matches the DB Id.
            SetId(entity, id);
            list.Add(entity);
        }

        _entities = list;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        await EnsureLoadedAsync();
        return _entities!.ToList();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        await EnsureLoadedAsync();
        return _entities!.FirstOrDefault(e => GetId(e) == id);
    }

    public async Task<T> AddAsync(T entity)
    {
        await EnsureLoadedAsync();

        // Generate a new Id. We could also let SQLite auto-generate, but this keeps behaviour
        // closer to the original JSON implementation.
        var nextId = _entities!.Count == 0 ? 1 : _entities.Max(e => GetId(e)) + 1;
        SetId(entity, nextId);

        _entities.Add(entity);
        await SaveAsync();

        return entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        await EnsureLoadedAsync();

        var id = GetId(entity);
        var index = _entities!.FindIndex(e => GetId(e) == id);
        if (index < 0)
            throw new InvalidOperationException($"Entity with id {id} not found.");

        _entities[index] = entity;
        await SaveAsync();

        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await EnsureLoadedAsync();

        var entity = _entities!.FirstOrDefault(e => GetId(e) == id);
        if (entity is null)
            return false;

        _entities.Remove(entity);
        await SaveAsync();

        return true;
    }

    public async Task SaveAsync()
    {
        if (_entities is null)
            return;

        try
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            // Simple approach: clear and reinsert every time SaveAsync is called.
            // For the scale of this project, this is fine and keeps the logic straightforward.
            var deleteCommandText = $"""
                DELETE FROM [{_tableName}];
            """;
            await using (var deleteCommand = connection.CreateCommand())
            {
                deleteCommand.CommandText = deleteCommandText;
                await deleteCommand.ExecuteNonQueryAsync();
            }

            var insertCommandText = $"""
                INSERT INTO [{_tableName}] (Id, Json)
                VALUES ($id, $json);
            """;

            foreach (var entity in _entities)
            {
                var id = GetId(entity);
                var json = JsonSerializer.Serialize(entity, _jsonOptions);

                await using var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = insertCommandText;
                insertCommand.Parameters.AddWithValue("$id", id);
                insertCommand.Parameters.AddWithValue("$json", json);
                await insertCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to save data to SQLite table '{_tableName}'", ex);
        }
    }
}
