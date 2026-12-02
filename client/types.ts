// These interfaces mirror the C# DTOs in /Dtos. Property names are camelCase because
// ASP.NET Core serializes JSON in camelCase by default.
// If you change a DTO in C#, change its interface here too.

/** Mirrors StoryTracker.Dtos.ReporterDto */
export interface ReporterDto {
  id: number;
  name: string;
  email: string;
  beat: string;
  wordsPerDay: number;
}

// TODO (candidate): add interfaces for your story DTOs, the import result, etc.
