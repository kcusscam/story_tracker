using StoryTracker.Models;

namespace StoryTracker.Data;

// Seeded through HasData in AppDbContext, so these rows are part of the migration.
public static class SeedData
{
    public static readonly Reporter[] Reporters =
    [
        new() { Id = 1, Name = "Dana Whitcomb", Email = "dana.whitcomb@example.com", Beat = "State Politics", WordsPerDay = 900 },
        new() { Id = 2, Name = "Marcus Ouellette", Email = "marcus.ouellette@example.com", Beat = "Business", WordsPerDay = 700 },
        new() { Id = 3, Name = "Priya Raman", Email = "priya.raman@example.com", Beat = "Environment", WordsPerDay = 600 },
        new() { Id = 4, Name = "Sam Thibodeau", Email = "sam.thibodeau@example.com", Beat = "Sports", WordsPerDay = 1200 },
    ];
}
