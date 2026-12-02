namespace StoryTracker.Dtos;

// What the API sends to the browser. Kept separate from the Reporter entity so the
// database shape and the API shape can change independently.
// Mirrored in TypeScript by ReporterDto in client/types.ts.
public record ReporterDto(int Id, string Name, string Email, string Beat, int WordsPerDay);
