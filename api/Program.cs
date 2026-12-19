using api.Data;
using api.Data.Seed;
using api.Endpoints;
using api.Labels;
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


//----------------------------------------------
var app = builder.Build();
//----------------------------------------------


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "blue-line.json");
    await BlueLineSeeder.SeedAsync(db, seedPath);
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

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

app.MapStationEndpoints();

//----------------------------------------------
app.Run();
//----------------------------------------------

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
