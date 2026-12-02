using Microsoft.EntityFrameworkCore;
using StoryTracker.Models;

namespace StoryTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Reporter> Reporters => Set<Reporter>();

    // TODO (candidate): add a DbSet for stories.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reporter>(reporter =>
        {
            reporter.Property(r => r.Name).HasMaxLength(100);
            reporter.Property(r => r.Email).HasMaxLength(200);
            reporter.Property(r => r.Beat).HasMaxLength(100);
            reporter.HasIndex(r => r.Email).IsUnique();
            reporter.HasData(SeedData.Reporters);
        });

        // TODO (candidate): configure the Story entity and its relationship to Reporter.
    }
}
