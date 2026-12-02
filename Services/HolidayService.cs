using Microsoft.Extensions.Options;
using StoryTracker.Options;

namespace StoryTracker.Services;

// Wraps the free Nager.Date public holiday API (https://date.nager.at). No API key needed.
// Registered in Program.cs as a typed HttpClient, so the injected HttpClient already has
// its BaseAddress set to Holidays:BaseUrl from appsettings.json.
public class HolidayService(HttpClient http, IOptions<HolidayOptions> options)
{
    private readonly HolidayOptions _options = options.Value;

    // TODO (candidate): return the dates in the given year that are days off in
    // _options.Subdivision. See ASSIGNMENT.md, part 5.
    public Task<IReadOnlyCollection<DateOnly>> GetHolidaysAsync(int year, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
