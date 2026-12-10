using TodoApi.Models;

namespace TodoApi.Services;

/// <summary>
/// Validacija ulaza za kreiranje zadatka. Vraća rječnik grešaka (prazan = validno),
/// u formatu koji Results.ValidationProblem direktno prihvata.
/// </summary>
public sealed class TodoValidator(TimeProvider timeProvider)
{
    public Dictionary<string, string[]> Validate(CreateTodoRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        var title = request.Title?.Trim();
        if (string.IsNullOrEmpty(title))
        {
            errors["title"] = ["Naslov je obavezan."];
        }
        else if (title.Length < TodoRules.TitleMinLength || title.Length > TodoRules.TitleMaxLength)
        {
            errors["title"] = [$"Naslov mora imati od {TodoRules.TitleMinLength} do {TodoRules.TitleMaxLength} znakova."];
        }

        if (request.Priority is null)
        {
            errors["priority"] = ["Prioritet je obavezan."];
        }
        else if (request.Priority < TodoRules.PriorityMin || request.Priority > TodoRules.PriorityMax)
        {
            errors["priority"] = [$"Prioritet mora biti od {TodoRules.PriorityMin} do {TodoRules.PriorityMax}."];
        }

        // "Danas" se računa po UTC-u iz TimeProvider-a, da bi testovi mogli zamrznuti vrijeme.
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        if (request.DueDate is { } due && due < today)
        {
            errors["dueDate"] = ["Rok ne može biti u prošlosti."];
        }

        return errors;
    }
}
