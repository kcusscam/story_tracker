namespace StoryTracker.Options;

// Bound from the "Holidays" section of appsettings.json.
public class HolidayOptions
{
    public const string Section = "Holidays";

    public string BaseUrl { get; set; } = "https://date.nager.at/api/v3/";
    public string CountryCode { get; set; } = "US";

    // ISO 3166-2 code for the state whose holidays count as days off.
    public string Subdivision { get; set; } = "US-ME";
}
