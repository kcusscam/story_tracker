namespace StoryTracker.Options;

// Bound from the "Feeds" section of appsettings.json.
// Paths are relative to the project folder (IWebHostEnvironment.ContentRootPath).
public class FeedOptions
{
    public const string Section = "Feeds";

    public string ImportFolder { get; set; } = "App_Data/import";
    public string ExportFolder { get; set; } = "App_Data/export";
}
