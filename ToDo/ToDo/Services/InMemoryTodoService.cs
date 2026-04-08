using TodoApi.Models;

namespace TodoApi.Services;

public class InMemoryTodoService : ITodoService
{
    private readonly List<TodoItem> _todos = new();
    private int _nextId = 1;

    public Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<TodoItem>>(_todos);
    }

    public Task<TodoItem?> GetByIdAsync(int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(item);
    }

    public Task<TodoItem> AddAsync(TodoItem item)
    {
        item.Id = _nextId++;
        _todos.Add(item);
        return Task.FromResult(item);
    }

    public Task<bool> UpdateAsync(TodoItem item)
    {
        var existing = _todos.FirstOrDefault(t => t.Id == item.Id);
        if (existing == null) return Task.FromResult(false);

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.IsCompleted = item.IsCompleted;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item == null) return Task.FromResult(false);

        _todos.Remove(item);
        return Task.FromResult(true);
    }

    public Task<bool> MarkCompleteAsync(int id)  // Incomplete / buggy stub
    {
        // TODO: Implement properly - set IsCompleted and CompletedAt
        // Current version has a bug with null handling
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item == null) return Task.FromResult(false);

        item.IsCompleted = true;
        // Missing: item.CompletedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }
}