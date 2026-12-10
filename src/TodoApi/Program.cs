using TodoApi.Models;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<TodoSettings>()
    .Bind(builder.Configuration.GetSection(TodoSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TodoValidator>();
builder.Services.AddSingleton<TodoService>();
builder.Services.AddProblemDetails();

var app = builder.Build();

var todos = app.MapGroup("/api/todos");

// GET /api/todos?completed=true|false
todos.MapGet("/", (bool? completed, TodoService service) =>
    Results.Ok(service.GetAll(completed)));

// GET /api/todos/stats
todos.MapGet("/stats", (TodoService service) =>
    Results.Ok(service.GetStats()));

// GET /api/todos/{id}
todos.MapGet("/{id:int}", (int id, TodoService service) =>
    service.GetById(id) is { } item ? Results.Ok(item) : Results.NotFound());

// POST /api/todos
todos.MapPost("/", (CreateTodoRequest request, TodoService service) =>
{
    var result = service.Create(request);
    return result.Status switch
    {
        CreateStatus.Created => Results.Created($"/api/todos/{result.Item!.Id}", result.Item),
        CreateStatus.Invalid => Results.ValidationProblem(result.Errors!),
        CreateStatus.LimitReached => Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Dostignut je maksimalan broj aktivnih zadataka."),
        _ => Results.StatusCode(StatusCodes.Status500InternalServerError),
    };
});

// PATCH /api/todos/{id}/complete
todos.MapPatch("/{id:int}/complete", (int id, TodoService service) =>
{
    var result = service.Complete(id);
    return result.Status switch
    {
        CompleteStatus.Completed => Results.Ok(result.Item),
        CompleteStatus.NotFound => Results.NotFound(),
        CompleteStatus.AlreadyCompleted => Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Zadatak je već završen."),
        _ => Results.StatusCode(StatusCodes.Status500InternalServerError),
    };
});

app.Run();

// Potrebno da WebApplicationFactory<Program> u API testovima vidi ulaznu tačku.
public partial class Program { }
