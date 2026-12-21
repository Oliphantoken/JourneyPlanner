using System.Threading.RateLimiting;
using api.Data;
using api.Data.Seed;
using api.Endpoints;
using api.Labels;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Add DB context, use PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
   options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")); 
});

var freshness = builder.Configuration.GetSection("Freshness").Get<FreshnessOptions>() ?? new FreshnessOptions();
builder.Services.AddSingleton(freshness);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<StatusService>();

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(OutageEndpoints.RateLimitPolicy, ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0
            }));
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(o => o.AddPolicy("web", p => p
    .WithOrigins(allowedOrigins)
    .WithMethods("GET", "POST")
    .WithHeaders("Content-Type")));

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
    o.ForwardLimit = null;
});

//----------------------------------------------
var app = builder.Build();
//----------------------------------------------

app.UseForwardedHeaders();

app.UseCors("web");

app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Seed:RunOnStartup"))
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "blue-line.json");
    await BlueLineSeeder.SeedAsync(db, seedPath);
    await StationDataSeeder.SeedAsync(db, Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "station-data.json"));
    if (app.Configuration.GetValue<bool>("SampleData:SeedOutages"))
        await SampleOutageSeeder.SeedAsync(db, app.Services.GetRequiredService<TimeProvider>());
}

app.UseHttpsRedirection();

app.MapGet("/health", async (AppDbContext context) =>
{
   var canConnect = await context.Database.CanConnectAsync();
   return Results.Ok(new
   {
       status = canConnect ? "healthy" : "degraded",
       database = canConnect ? "connected" : "unavailable",
       timestamp = DateTime.UtcNow
   }); 
});
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
app.MapOutageEndpoints();
app.MapStationEndpoints();
app.MapJourneyEndpoints();

//----------------------------------------------
app.Run();
//----------------------------------------------
