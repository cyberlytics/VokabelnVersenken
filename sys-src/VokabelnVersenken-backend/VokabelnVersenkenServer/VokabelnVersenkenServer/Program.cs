using Microsoft.EntityFrameworkCore;
using VokabelnVersenkenServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<VokabelnContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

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
 * Join an existing game if available, otherwise create a new game
 */
app.MapGet("/PlayGame", (string name) =>
{
    // find open game
    Game? game = vokab.Games.Find(g => g.Status ==  (int)Game.GameStatus.WaitingForPlayer);
    // create new game if there are no open games
    if (game == null)
    {
        game = vokab.AddGame();
    }
    // try adding player to game
    Player? player = vokab.AddPlayer(game.Id, name);
    if (player == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR", "An Error has occured. Please try again."));
    }
    
    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, status = game.Status.ToString()});
}).WithName("PlayGame");

/*
 * Join an existing game
 */
app.MapGet("/JoinGame", (int gameId, string name) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }
    // try adding player to game
    Player? player = vokab.AddPlayer(game.Id, name);
    if (player == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_FULL", "The game is full. No new players can join."));
    }

    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, status = game.Status.ToString()});
}).WithName("JoinGame");

/*
 * Create a new game
 */
app.MapGet("/CreateGame", (string name) =>
{
    // create game
    Game game = vokab.AddGame();

    // try adding player to game
    Player? player = vokab.AddPlayer(game.Id, name);
    if (player == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR", "An Error has occured. Please try again."));
    }
    
    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, status = game.Status.ToString()});
}).WithName("CreateGame"); //temp

/*
 * Get a vocabulary question
 */
app.MapGet("/GetVocabularyQuestion",
async (int gameId, int playerId, VokabelnContext db) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);

    if (game == null)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_GAME_NOT_FOUND",
                "The Provided game ID does not exist."
            )
        );
    }

    // check which player is asking
    Player player;

    if (game.PlayerA.Id == playerId)
    {
        player = game.PlayerA;
    }
    else if (game.PlayerB.Id == playerId)
    {
        player = game.PlayerB;
    }
    else
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_PLAYER_NOT_FOUND",
                "The Provided player ID does not exist for this game."
            )
        );
    }

    // Get random vocabulary from database
    var count = await db.Vocabulary.CountAsync();

    if (count == 0)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_NO_VOCABULARY",
                "No vocabulary found."
            )
        );
    }

    var vocabulary = await db.Vocabulary
        .Skip(Random.Shared.Next(count))
        .FirstAsync();

    string question = vocabulary.GermanWord;

    string[] answers =
    {
        vocabulary.EnglishWord,
        vocabulary.WrongWord1,
        vocabulary.WrongWord2
    };

    return new Response(
        Response.ResponseStatus.Success,
        new
        {
            user_id = player.Id,
            game_id = game.Id,
            question,
            answers
        }
    );
}).WithName("GetVocabularyQuestion");

/*
 * Get an error message
 */
app.MapGet("/GetError", () => new Response(Response.ResponseStatus.Error, new Error("ERROR_TEST", "This is a test error."))).WithName("GetError");
/*
 * Place a new Ship
 */
app.MapGet("/AddShip", (int gameId, int playerId, int type, int x, int y, char orientation) =>
{
    if (type > 4 || type < 0)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_INVALID_SHIP",
                "The ship placement is invalid."
            )
        );
    }

    Ship newShip = new Ship(type, x, y, orientation);
    int retAddShip = vokab.addShip(gameId, playerId, newShip);

    if (retAddShip == -1)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_INVALID_SHIP",
                "The ship placement is invalid."
            )
        );
    }

    return new Response(
        Response.ResponseStatus.Success,
        new
        {
            game_id = gameId,
            player_id = playerId,
            ship = newShip
        }
    );
})
.WithName("AddShip");

app.MapGet("/ConfirmPlacement", (int gameId, int playerId) =>
{
    int result = vokab.ConfirmPlacement(gameId, playerId);

    if (result == -1)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_PLACEMENT_INCOMPLETE",
                "Not all required ships have been placed."
            )
        );
    }

    Game? game = vokab.Games.Find(g => g.Id == gameId);

    return new Response(
        Response.ResponseStatus.Success,
        new
        {
            game_id = gameId,
            player_id = playerId,
            game_status = game?.Status
        }
    );
})
.WithName("ConfirmPlacement");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}