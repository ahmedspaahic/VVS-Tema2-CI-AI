using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace TodoApi.ApiTests;

/// <summary>
/// Podiže cijeli API u memoriji (pravi HTTP pipeline, bez mreže).
/// Kontrolišemo samo okruženje: konfiguraciju (limit) i sat (fiksni datum),
/// da bi očekivani rezultati bili poznati unaprijed.
/// </summary>
public sealed class TodoApiFactory : WebApplicationFactory<Program>
{
    /// <summary>Fiksni "sada" za sve API testove: 10. 1. 2027. 12:00 UTC.</summary>
    public static readonly DateTimeOffset Now = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);
    public static readonly DateOnly Today = DateOnly.FromDateTime(Now.UtcDateTime);

    public int MaxActiveItems { get; init; } = 100;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Todo:MaxActiveItems"] = MaxActiveItems.ToString(),
            }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new FixedTimeProvider(Now));
        });
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
