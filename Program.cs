using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoryTracker.Data;
using StoryTracker.Endpoints;
using StoryTracker.Options;
using StoryTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("StoryTracker")));

builder.Services.Configure<FeedOptions>(builder.Configuration.GetSection(FeedOptions.Section));
builder.Services.Configure<HolidayOptions>(builder.Configuration.GetSection(HolidayOptions.Section));

builder.Services.AddHttpClient<HolidayService>((services, http) =>
{
    var options = services.GetRequiredService<IOptions<HolidayOptions>>().Value;
    http.BaseAddress = new Uri(options.BaseUrl);
});

// API responses send enums as strings ("InProgress") instead of numbers.
// Note: this only applies to HTTP request/response bodies, not to JsonSerializer calls you make yourself.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();

var app = builder.Build();

// Create or upgrade the SQLite database on startup so there is no manual step.
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "App_Data"));
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapReporterEndpoints();

// TODO (candidate): map your story, import and export endpoints here.

app.Run();
