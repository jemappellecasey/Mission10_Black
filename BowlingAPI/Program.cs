using Microsoft.EntityFrameworkCore;
using BowlingAPI;
using BowlingAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "..", "BowlingLeague.sqlite");
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapGet("/api/bowlers", async (BowlingLeagueContext db) =>
{
    var bowlers = await db.Bowlers
        .Include(b => b.Team)
        .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
        .OrderBy(b => b.BowlerLastName)
        .ThenBy(b => b.BowlerFirstName)
        .ToListAsync();
    var result = bowlers.Select(b => new BowlerResponse(
        BowlerName: string.Join(" ", new[] { b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName }.Where(s => !string.IsNullOrWhiteSpace(s))),
        TeamName: b.Team!.TeamName,
        Address: b.BowlerAddress,
        City: b.BowlerCity,
        State: b.BowlerState,
        Zip: b.BowlerZip,
        PhoneNumber: b.BowlerPhoneNumber
    )).ToList();
    return Results.Ok(result);
})
.WithName("GetBowlers");

app.Run();
