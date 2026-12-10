using Microsoft.Extensions.Options;
using TodoApi.Models;

namespace TodoApi.Services;

public enum CreateStatus { Created, Invalid, LimitReached }

public sealed record CreateResult(CreateStatus Status, TodoItem? Item = null, Dictionary<string, string[]>? Errors = null);

public enum CompleteStatus { Completed, NotFound, AlreadyCompleted }

public sealed record CompleteResult(CompleteStatus Status, TodoItem? Item = null);

/// <summary>
/// Poslovna logika + memorijsko skladište. Registruje se kao singleton,
/// pa je pristup listi zaštićen lock-om (više HTTP zahtjeva paralelno).
/// </summary>
public sealed class TodoService(TodoValidator validator, TimeProvider timeProvider, IOptions<TodoSettings> settings)
{
    private readonly List<TodoItem> _items = [];
    private readonly Lock _lock = new();
    private int _nextId = 1;

    public CreateResult Create(CreateTodoRequest request)
    {
        var errors = validator.Validate(request);
        if (errors.Count > 0)
        {
            return new CreateResult(CreateStatus.Invalid, Errors: errors);
        }

        lock (_lock)
        {
            var activeCount = _items.Count(i => !i.IsCompleted);
            if (activeCount >= settings.Value.MaxActiveItems)
            {
                return new CreateResult(CreateStatus.LimitReached);
            }

            var item = new TodoItem
            {
                Id = _nextId++,
                Title = request.Title!.Trim(),
                Priority = request.Priority!.Value,
                DueDate = request.DueDate,
                CreatedAt = timeProvider.GetUtcNow(),
            };
            _items.Add(item);
            return new CreateResult(CreateStatus.Created, item);
        }
    }

    public IReadOnlyList<TodoItem> GetAll(bool? completed = null)
    {
        lock (_lock)
        {
            return _items
                .Where(i => completed is null || i.IsCompleted == completed)
                .ToList();
        }
    }

    public TodoItem? GetById(int id)
    {
        lock (_lock)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }
    }

    public CompleteResult Complete(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item is null)
            {
                return new CompleteResult(CompleteStatus.NotFound);
            }

            if (item.IsCompleted)
            {
                return new CompleteResult(CompleteStatus.AlreadyCompleted, item);
            }

            item.IsCompleted = true;
            item.CompletedAt = timeProvider.GetUtcNow();
            return new CompleteResult(CompleteStatus.Completed, item);
        }
    }

    public TodoStats GetStats()
    {
        lock (_lock)
        {
            var total = _items.Count;
            var completed = _items.Count(i => i.IsCompleted);
            // Procenat završenih, zaokružen na 1 decimalu. Prazna lista -> 0 (izbjegavamo dijeljenje nulom).
            var completionRate = total == 0
                ? 0.0
                : Math.Round((double)completed / total * 100, 1);
            return new TodoStats(total, completed, total - completed, completionRate);
        }
    }
}
