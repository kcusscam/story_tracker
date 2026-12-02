namespace StoryTracker.Models;

public class Reporter
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Beat { get; set; }

    // How many finished words this reporter typically produces in one working day.
    // Used by the deadline calculation.
    public int WordsPerDay { get; set; }

    // TODO (candidate): add a navigation property for this reporter's stories.
}
