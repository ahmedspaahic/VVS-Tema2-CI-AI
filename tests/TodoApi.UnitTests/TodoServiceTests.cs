using Microsoft.Extensions.Options;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.UnitTests;

public class TodoServiceTests
{
    private static TodoService CreateService(int maxActiveItems = 100, TimeProvider? time = null)
    {
        time ??= new FixedTimeProvider();
        var settings = Options.Create(new TodoSettings { MaxActiveItems = maxActiveItems });
        return new TodoService(new TodoValidator(time), time, settings);
    }

    private static CreateTodoRequest Request(string title = "Zadatak") => new(title, 2, null);

    [Fact]
    public void Create_ValidRequest_AssignsIncrementingIds()
    {
        var service = CreateService();

        var first = service.Create(Request("Prvi"));
        var second = service.Create(Request("Drugi"));

        Assert.Equal(1, first.Item!.Id);
        Assert.Equal(2, second.Item!.Id);
    }

    [Fact]
    public void Create_TitleWithSpaces_StoresTrimmedTitle()
    {
        var service = CreateService();

        var result = service.Create(Request("  Kupiti hljeb  "));

        Assert.Equal("Kupiti hljeb", result.Item!.Title);
    }

    [Fact]
    public void Create_InvalidRequest_ReturnsInvalidAndDoesNotStore()
    {
        var service = CreateService();

        var result = service.Create(new CreateTodoRequest("ab", 2, null));

        Assert.Equal(CreateStatus.Invalid, result.Status);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void Create_ActiveLimitReached_ReturnsLimitReached()
    {
        var service = CreateService(maxActiveItems: 2);
        service.Create(Request("Prvi"));
        service.Create(Request("Drugi"));

        var result = service.Create(Request("Treci"));

        Assert.Equal(CreateStatus.LimitReached, result.Status);
    }

    [Fact]
    public void Create_CompletedItemsDoNotCountTowardLimit_ReturnsCreated()
    {
        var service = CreateService(maxActiveItems: 1);
        var first = service.Create(Request("Prvi"));
        service.Complete(first.Item!.Id);

        var result = service.Create(Request("Drugi"));

        Assert.Equal(CreateStatus.Created, result.Status);
    }

    [Fact]
    public void Complete_ActiveItem_SetsCompletedAtFromTimeProvider()
    {
        var now = new DateTimeOffset(2027, 1, 5, 8, 30, 0, TimeSpan.Zero);
        var service = CreateService(time: new FixedTimeProvider(now));
        var created = service.Create(Request());

        var result = service.Complete(created.Item!.Id);

        Assert.Equal(CompleteStatus.Completed, result.Status);
        Assert.True(result.Item!.IsCompleted);
        Assert.Equal(now, result.Item.CompletedAt);
    }

    [Fact]
    public void Complete_AlreadyCompletedItem_ReturnsAlreadyCompleted()
    {
        var service = CreateService();
        var created = service.Create(Request());
        service.Complete(created.Item!.Id);

        var result = service.Complete(created.Item.Id);

        Assert.Equal(CompleteStatus.AlreadyCompleted, result.Status);
    }

    [Fact]
    public void Complete_UnknownId_ReturnsNotFound()
    {
        var service = CreateService();

        var result = service.Complete(999);

        Assert.Equal(CompleteStatus.NotFound, result.Status);
    }

    [Fact]
    public void GetStats_EmptyList_ReturnsZeroRate()
    {
        var service = CreateService();

        var stats = service.GetStats();

        Assert.Equal(new TodoStats(0, 0, 0, 0), stats);
    }

    [Fact]
    public void GetStats_OneOfThreeCompleted_ReturnsRateRoundedToOneDecimal()
    {
        var service = CreateService();
        var first = service.Create(Request("Prvi"));
        service.Create(Request("Drugi"));
        service.Create(Request("Treci"));
        service.Complete(first.Item!.Id);

        var stats = service.GetStats();

        Assert.Equal(3, stats.Total);
        Assert.Equal(1, stats.Completed);
        Assert.Equal(2, stats.Active);
        Assert.Equal(33.3, stats.CompletionRate);
    }

    [Fact]
    public void GetAll_FilterCompleted_ReturnsOnlyMatchingItems()
    {
        var service = CreateService();
        var first = service.Create(Request("Prvi"));
        service.Create(Request("Drugi"));
        service.Complete(first.Item!.Id);

        var completed = service.GetAll(completed: true);
        var active = service.GetAll(completed: false);

        Assert.Single(completed);
        Assert.Equal("Prvi", completed[0].Title);
        Assert.Single(active);
        Assert.Equal("Drugi", active[0].Title);
    }
}
