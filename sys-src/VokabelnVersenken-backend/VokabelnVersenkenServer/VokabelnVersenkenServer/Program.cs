using VokabelnVersenkenServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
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

VokabelnVersenken vokab = new VokabelnVersenken(); //temp

/*
 * Create a new game
 */
app.MapGet("/CreateGame", () =>
{

    var game = vokab.AddGame();
    var player = vokab.AddPlayer(game.Id, "Niklas");
    return game;
}).WithName("CreateGame"); //temp

/*
 * Get an error message
 */
app.MapGet("/GetError", () => new Error("ERROR_TEST" ,"This is an error.")).WithName("GetError");

/*
 * Place a new Ship
 */
app.MapPost("/AddShip", (int gameId, int playerId, int type, int x, int y, char orientation, int length) =>
{
    Ship newShip = new Ship(type, x, y, orientation, length);
    int retAddShip = vokab.addShip(gameId, playerId, newShip);

    if (retAddShip == -1)
    {
        return Results.Ok(new
        {
            status = "error",
            message = $"Ship '{type}' not added",
            data = newShip
        });
    }

    return Results.Ok(new
    {
        status = "success",
        message = $"Ship '{type}' added",
        data = newShip
    });
})
.WithName("AddShip");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}