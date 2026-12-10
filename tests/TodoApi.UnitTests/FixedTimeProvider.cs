namespace TodoApi.UnitTests;

/// <summary>
/// Stub za vrijeme: uvijek vraća isti trenutak. Time su testovi deterministički
/// (ne zavise od toga kada se pokreću), što je suprotno od flaky testa.
/// </summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public static readonly DateTimeOffset Default = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);

    public FixedTimeProvider() : this(Default) { }

    public override DateTimeOffset GetUtcNow() => now;
}
