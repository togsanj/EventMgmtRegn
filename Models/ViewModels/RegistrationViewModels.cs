namespace EventMgmtRegn.Models.ViewModels;

// User ne jo bhara aur jo errors aaye (form dobara dikhane ke liye)
public class RegistrationInput
{
    public Dictionary<string, string[]> Values { get; set; } = new();
    public Dictionary<string, string> Errors { get; set; } = new();
    public string? GeneralError { get; set; }

    public string Value(string key) =>
        Values.TryGetValue(key, out var v) && v.Length > 0 ? v[0] : string.Empty;

    public bool Has(string key, string option) =>
        Values.TryGetValue(key, out var v) && v.Contains(option);

    public string? Error(string key) => Errors.GetValueOrDefault(key);
}

public record AnswerItem(int FieldId, string Label, string Value);

public class NewRegistration
{
    public int EventId { get; set; }
    public int TicketCategoryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public List<AnswerItem> Answers { get; set; } = new();
}

public class RegistrationDetails
{
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TicketName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string Mode { get; set; } = string.Empty;
    public string? Venue { get; set; }
    public string? ContactEmail { get; set; }
}

// Code mila = success; Page mila = errors ke saath form; dono null = 404
public record RegisterOutcome(LandingPageViewModel? Page = null, string? Code = null, bool EmailSent = false);