namespace TodoApi.Models;

/// <summary>Jedan zadatak (to-do) u memorijskoj "bazi".</summary>
public sealed class TodoItem
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public int Priority { get; init; }
    public DateOnly? DueDate { get; init; }
    public bool IsCompleted { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? CompletedAt { get; set; }
}

/// <summary>Tijelo POST /api/todos zahtjeva. Polja su nullable da bismo mogli prijaviti "obavezno polje".</summary>
public sealed record CreateTodoRequest(string? Title, int? Priority, DateOnly? DueDate);

/// <summary>Odgovor GET /api/todos/stats.</summary>
public sealed record TodoStats(int Total, int Completed, int Active, double CompletionRate);
