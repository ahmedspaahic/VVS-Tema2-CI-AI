using System.ComponentModel.DataAnnotations;

namespace TodoApi.Services;

/// <summary>
/// Konfiguracija aplikacije (sekcija "Todo" u appsettings.json ili env varijabla Todo__MaxActiveItems).
/// Validira se pri pokretanju (ValidateOnStart): pogrešna konfiguracija ruši aplikaciju odmah, a ne tek pri prvom zahtjevu.
/// </summary>
public sealed class TodoSettings
{
    public const string SectionName = "Todo";

    /// <summary>Maksimalan broj aktivnih (nezavršenih) zadataka.</summary>
    [Range(1, 1000)]
    public int MaxActiveItems { get; set; }
}
