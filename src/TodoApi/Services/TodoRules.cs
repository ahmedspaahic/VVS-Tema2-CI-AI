namespace TodoApi.Services;

/// <summary>
/// Poslovna pravila iz specifikacije (docs/specifikacija-api.md).
/// Granice su na jednom mjestu da ih i testovi i kod dijele istim imenima.
/// </summary>
public static class TodoRules
{
    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 50;
    public const int PriorityMin = 1;
    public const int PriorityMax = 5;
}
