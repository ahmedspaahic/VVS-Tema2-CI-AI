namespace TodoApi.ApiTests;

// Vlastiti DTO-ovi testnog projekta: test opisuje UGOVOR API-ja (JSON), a ne interne klase.
// Ako neko preimenuje polje u aplikaciji, ovi testovi to treba da uhvate.
public sealed record TodoDto(int Id, string Title, int Priority, DateOnly? DueDate, bool IsCompleted, DateTimeOffset? CompletedAt);

public sealed record TodoStatsDto(int Total, int Completed, int Active, double CompletionRate);
