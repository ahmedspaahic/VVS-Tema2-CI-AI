using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace TodoApi.ApiTests;

/// <summary>
/// Black-box API testovi. Svaki test ima ID iz tabele test slučajeva (docs/test-slucajevi.md).
/// Svaki test pravi svoju instancu aplikacije, pa testovi ne dijele stanje i redoslijed nije bitan.
/// </summary>
public class TodoApiTests : IDisposable
{
    private const string BaseUrl = "/api/todos";
    private readonly List<TodoApiFactory> _factories = [];

    private HttpClient CreateClient(int maxActiveItems = 100)
    {
        var factory = new TodoApiFactory { MaxActiveItems = maxActiveItems };
        _factories.Add(factory);
        return factory.CreateClient();
    }

    public void Dispose()
    {
        foreach (var factory in _factories)
        {
            factory.Dispose();
        }
        GC.SuppressFinalize(this);
    }

    private static Task<HttpResponseMessage> PostTodo(HttpClient client, object body) =>
        client.PostAsJsonAsync(BaseUrl, body);

    private static async Task<TodoDto> CreateTodo(HttpClient client, string title = "Zadatak", int priority = 3)
    {
        var response = await PostTodo(client, new { title, priority });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TodoDto>())!;
    }

    private static async Task<JsonElement> ReadValidationErrors(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("errors").Clone();
    }

    // ---------- POST /api/todos: validne klase ----------

    [Fact]
    public async Task TC01_PostValidTodo_Returns201WithLocationAndBody()
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = "Napisati izvjestaj", priority = 3 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var todo = await response.Content.ReadFromJsonAsync<TodoDto>();
        Assert.Equal("Napisati izvjestaj", todo!.Title);
        Assert.Equal(3, todo.Priority);
        Assert.False(todo.IsCompleted);
        Assert.EndsWith($"/api/todos/{todo.Id}", response.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData(3)]   // TC02: donja granica naslova
    [InlineData(50)]  // TC03: gornja granica naslova
    public async Task TC02_TC03_PostTitleAtLengthBoundary_Returns201(int length)
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = new string('x', length), priority = 1 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]  // TC04: donja granica prioriteta
    [InlineData(5)]  // TC05: gornja granica prioriteta
    public async Task TC04_TC05_PostPriorityAtBoundary_Returns201(int priority)
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = "Granica", priority });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task TC06_PostDueDateToday_Returns201()
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = "Rok danas", priority = 2, dueDate = TodoApiFactory.Today });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // ---------- POST /api/todos: nevalidne klase ----------

    [Theory]
    [InlineData(2)]   // TC07: ispod donje granice
    [InlineData(51)]  // TC08: iznad gornje granice
    public async Task TC07_TC08_PostTitleOutsideLengthBounds_Returns400WithTitleError(int length)
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = new string('x', length), priority = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadValidationErrors(response)).TryGetProperty("title", out _));
    }

    [Fact]
    public async Task TC09_PostMissingTitle_Returns400WithTitleError()
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { priority = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadValidationErrors(response)).TryGetProperty("title", out _));
    }

    [Theory]
    [InlineData(0)]  // TC10: ispod donje granice
    [InlineData(6)]  // TC11: iznad gornje granice
    public async Task TC10_TC11_PostPriorityOutOfRange_Returns400WithPriorityError(int priority)
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = "Prioritet", priority });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadValidationErrors(response)).TryGetProperty("priority", out _));
    }

    [Fact]
    public async Task TC12_PostDueDateYesterday_Returns400WithDueDateError()
    {
        var client = CreateClient();

        var response = await PostTodo(client, new { title = "Rok jucer", priority = 2, dueDate = TodoApiFactory.Today.AddDays(-1) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadValidationErrors(response)).TryGetProperty("dueDate", out _));
    }

    [Fact]
    public async Task TC13_PostMalformedJson_Returns400()
    {
        var client = CreateClient();
        var content = new StringContent("{ \"title\": \"Bez kraja\", ", Encoding.UTF8, "application/json");

        var response = await client.PostAsync(BaseUrl, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TC14_PostWhenActiveLimitReached_Returns409()
    {
        var client = CreateClient(maxActiveItems: 2);
        await CreateTodo(client, "Prvi");
        await CreateTodo(client, "Drugi");

        var response = await PostTodo(client, new { title = "Treci", priority = 3 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task TC22_PostSeveralRandomValidTodos_AllReturn201()
    {
        // Nasumični testni podaci: različit naslov i prioritet pri svakom pokretanju.
        var client = CreateClient();

        var random = new Random();

        for (var i = 0; i < 4; i++)
        {
            var titleLength = random.Next(3, 51);

            var title = new string(
                Enumerable.Range(0, titleLength)
                    .Select(_ => (char)random.Next('a', 'z' + 1))
                    .ToArray()
            );

            var priority = random.Next(1, 6);

            var dueDate = DateOnly.FromDateTime(DateTime.UtcNow)
                .AddDays(random.Next(0, 31));

            var response = await PostTodo(client, new { title, priority, dueDate });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }

    // ---------- GET /api/todos/{id} ----------

    [Fact]
    public async Task TC15_GetExistingTodo_Returns200WithSameTodo()
    {
        var client = CreateClient();
        var created = await CreateTodo(client, "Procitati predavanje");

        var todo = await client.GetFromJsonAsync<TodoDto>($"{BaseUrl}/{created.Id}");

        Assert.Equal(created.Id, todo!.Id);
        Assert.Equal("Procitati predavanje", todo.Title);
    }

    [Fact]
    public async Task TC16_GetNonExistingTodo_Returns404()
    {
        var client = CreateClient();

        var response = await client.GetAsync($"{BaseUrl}/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- PATCH /api/todos/{id}/complete ----------

    [Fact]
    public async Task TC17_CompleteActiveTodo_Returns200AndMarksCompleted()
    {
        var client = CreateClient();
        var created = await CreateTodo(client);

        var response = await client.PatchAsync($"{BaseUrl}/{created.Id}/complete", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var todo = await response.Content.ReadFromJsonAsync<TodoDto>();
        Assert.True(todo!.IsCompleted);
        Assert.Equal(TodoApiFactory.Now, todo.CompletedAt);
    }

    [Fact]
    public async Task TC18_CompleteAlreadyCompletedTodo_Returns409()
    {
        var client = CreateClient();
        var created = await CreateTodo(client);
        await client.PatchAsync($"{BaseUrl}/{created.Id}/complete", null);

        var response = await client.PatchAsync($"{BaseUrl}/{created.Id}/complete", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task TC19_CompleteNonExistingTodo_Returns404()
    {
        var client = CreateClient();

        var response = await client.PatchAsync($"{BaseUrl}/999/complete", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- GET /api/todos i /api/todos/stats ----------

    [Fact]
    public async Task TC20_GetTodosFilteredByCompleted_ReturnsOnlyCompleted()
    {
        var client = CreateClient();
        var first = await CreateTodo(client, "Zavrsen");
        await CreateTodo(client, "Aktivan");
        await client.PatchAsync($"{BaseUrl}/{first.Id}/complete", null);

        var todos = await client.GetFromJsonAsync<List<TodoDto>>($"{BaseUrl}?completed=true");

        var only = Assert.Single(todos!);
        Assert.Equal("Zavrsen", only.Title);
    }

    [Fact]
    public async Task TC21_GetStatsOneOfThreeCompleted_ReturnsCompletionRate33Point3()
    {
        var client = CreateClient();
        var first = await CreateTodo(client, "Prvi");
        await CreateTodo(client, "Drugi");
        await CreateTodo(client, "Treci");
        await client.PatchAsync($"{BaseUrl}/{first.Id}/complete", null);

        var stats = await client.GetFromJsonAsync<TodoStatsDto>($"{BaseUrl}/stats");

        Assert.Equal(new TodoStatsDto(3, 1, 2, 33.3), stats);
    }
}
