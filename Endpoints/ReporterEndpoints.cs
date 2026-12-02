using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StoryTracker.Data;
using StoryTracker.Dtos;

namespace StoryTracker.Endpoints;

// Worked example: use this as the pattern for your story endpoints.
public static class ReporterEndpoints
{
    public static RouteGroupBuilder MapReporterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reporters");

        // GET /api/reporters
        group.MapGet("/", async (AppDbContext db) =>
            await db.Reporters
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new ReporterDto(r.Id, r.Name, r.Email, r.Beat, r.WordsPerDay))
                .ToListAsync());

        // GET /api/reporters/{id}
        group.MapGet("/{id:int}", async Task<Results<Ok<ReporterDto>, NotFound>> (int id, AppDbContext db) =>
        {
            var reporter = await db.Reporters
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new ReporterDto(r.Id, r.Name, r.Email, r.Beat, r.WordsPerDay))
                .FirstOrDefaultAsync();

            return reporter is null ? TypedResults.NotFound() : TypedResults.Ok(reporter);
        });

        // TODO (candidate): POST /api/reporters/{id}/export

        return group;
    }
}
