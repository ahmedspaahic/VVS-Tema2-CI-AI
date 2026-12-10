using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.UnitTests;

/// <summary>
/// Unit testovi validatora. Naziv: Metoda_Scenarij_OčekivaniRezultat (Osherove notacija iz Predavanja 6).
/// </summary>
public class TodoValidatorTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(FixedTimeProvider.Default.UtcDateTime);
    private readonly TodoValidator _validator = new(new FixedTimeProvider());

    private static CreateTodoRequest ValidRequest() => new("Kupiti mlijeko", 3, null);

    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        var errors = _validator.Validate(ValidRequest());

        Assert.Empty(errors);
    }

    // BVA za dužinu naslova: granice 3 i 50, plus vrijednosti neposredno ispod/iznad.
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(49)]
    [InlineData(50)]
    public void Validate_TitleLengthWithinBounds_ReturnsNoTitleError(int length)
    {
        var request = ValidRequest() with { Title = new string('a', length) };

        var errors = _validator.Validate(request);

        Assert.False(errors.ContainsKey("title"));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(51)]
    public void Validate_TitleLengthOutOfBounds_ReturnsTitleError(int length)
    {
        var request = ValidRequest() with { Title = new string('a', length) };

        var errors = _validator.Validate(request);

        Assert.True(errors.ContainsKey("title"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    public void Validate_TitleMissingOrWhitespace_ReturnsTitleError(string? title)
    {
        var request = ValidRequest() with { Title = title };

        var errors = _validator.Validate(request);

        Assert.True(errors.ContainsKey("title"));
    }

    [Fact]
    public void Validate_TitleWithSurroundingSpaces_IsTrimmedBeforeLengthCheck()
    {
        // "  ab  " ima 6 znakova, ali nakon trim-a samo 2 -> nevalidno.
        var request = ValidRequest() with { Title = "  ab  " };

        var errors = _validator.Validate(request);

        Assert.True(errors.ContainsKey("title"));
    }

    // BVA za prioritet: validan raspon 1..5.
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(5, false)]
    [InlineData(6, true)]
    public void Validate_PriorityBoundaries_ReturnsExpectedResult(int priority, bool expectError)
    {
        var request = ValidRequest() with { Priority = priority };

        var errors = _validator.Validate(request);

        Assert.Equal(expectError, errors.ContainsKey("priority"));
    }

    [Fact]
    public void Validate_PriorityMissing_ReturnsPriorityError()
    {
        var request = ValidRequest() with { Priority = null };

        var errors = _validator.Validate(request);

        Assert.True(errors.ContainsKey("priority"));
    }

    // BVA za rok: granica je "danas" (validno), jučer je nevalidno.
    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, false)]
    [InlineData(1, false)]
    public void Validate_DueDateRelativeToToday_ReturnsExpectedResult(int daysFromToday, bool expectError)
    {
        var request = ValidRequest() with { DueDate = Today.AddDays(daysFromToday) };

        var errors = _validator.Validate(request);

        Assert.Equal(expectError, errors.ContainsKey("dueDate"));
    }
}
