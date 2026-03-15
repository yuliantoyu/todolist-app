using System.Data;
using Dapper;
using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<Todo>> GetAllAsync();
    Task<Todo?> GetByIdAsync(int id);
    Task<Todo> CreateAsync(CreateTodoRequest request);
    Task<Todo?> UpdateAsync(int id, UpdateTodoRequest request);
    Task<bool> DeleteAsync(int id);
}

public class TodoService : ITodoService
{
    private readonly IDbConnection _db;

    public TodoService(IDbConnection db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Todo>> GetAllAsync()
    {
        const string sql = "SELECT * FROM todos ORDER BY created_at DESC";
        return await _db.QueryAsync<Todo>(sql);
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM todos WHERE id = @Id";
        return await _db.QueryFirstOrDefaultAsync<Todo>(sql, new { Id = id });
    }

    public async Task<Todo> CreateAsync(CreateTodoRequest request)
    {
        const string sql = @"
            INSERT INTO todos (title, description, is_completed) 
            VALUES (@Title, @Description, FALSE);
            SELECT * FROM todos WHERE id = LAST_INSERT_ID();";
        
        return await _db.QueryFirstAsync<Todo>(sql, new 
        { 
            request.Title, 
            request.Description 
        });
    }

    public async Task<Todo?> UpdateAsync(int id, UpdateTodoRequest request)
    {
        var existing = await GetByIdAsync(id);
        if (existing == null) return null;

        const string sql = @"
            UPDATE todos 
            SET title = @Title, 
                description = @Description, 
                is_completed = @IsCompleted
            WHERE id = @Id;
            SELECT * FROM todos WHERE id = @Id;";

        return await _db.QueryFirstOrDefaultAsync<Todo>(sql, new
        {
            Id = id,
            Title = request.Title ?? existing.Title,
            Description = request.Description ?? existing.Description,
            IsCompleted = request.IsCompleted ?? existing.IsCompleted
        });
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM todos WHERE id = @Id";
        var affected = await _db.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
