using VokabelnVersenkenServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ========== ÄNDERUNG HEUTE: CORS-Konfiguration ==========
// Grund: Frontend (Vite Dev-Server) läuft auf anderem Port (5173/5174/3000)
//        und Browser blockiert Cross-Origin Requests ohne CORS-Header.
//        Diese Policy erlaubt Requests vom lokalen Frontend zum Backend.
// =========================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:3000").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ========== ÄNDERUNG HEUTE: CORS-Middleware aktivieren ==========
// Muss VOR UseHttpsRedirection() kommen, damit CORS-Header gesetzt werden.
// ===================================================================
app.UseCors("AllowLocal");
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
 * Get an error message
 */
app.MapGet("/GetError", () => new Response(Response.ResponseStatus.Error, new Error("ERROR_TEST", "This is a test error."))).WithName("GetError");


// ========== ÄNDERUNG HEUTE: Neuer GET /GetGame Endpoint ==========
// Grund: Frontend braucht einen Weg, um den aktuellen Spielstatus abzufragen.
//        Nach CreateGame/PlayGame/JoinGame nutzt Frontend Polling (alle 1,5s),
//        um zu erkennen, wenn der zweite Spieler beitritt (Status wechselt von 1 zu 2).
//        
// Funktion:
//   - Input: gameId (Query-Parameter)
//   - Output: game_id, status (0=Init, 1=WaitingForPlayer, 2=Running), playerA, playerB
//   - Error: "The Provided game ID does not exist." falls Spiel nicht existiert.
// 
// Frontend Workflow:
//   1. Spieler erstellt/tritt Partie bei → erhält game_id und status
//   2. Falls status=1 (WaitingForPlayer), startet Frontend einen Polling-Loop
//   3. Pollt alle 1,5 Sekunden: GET /GetGame?gameId={id}
//   4. Sobald status != 1 (also 2=Running), springt Frontend zur GameView
// 
// Beispiel Response:
//   {
//     "status": "success",
//     "payload": {
//       "game_id": 0,
//       "status": 2,
//       "playerA": { "id": 0, "name": "Alice" },
//       "playerB": { "id": 1, "name": "Bob" }
//     }
//   }
// ===================================================================
/*
 * Get game info / status
 */
app.MapGet("/GetGame", (int gameId) =>
{
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }

    return new Response(Response.ResponseStatus.Success, new {
        game_id = game.Id,
        status = game.Status,
        playerA = game.PlayerA != null ? new { id = game.PlayerA.Id, name = game.PlayerA.Name } : null,
        playerB = game.PlayerB != null ? new { id = game.PlayerB.Id, name = game.PlayerB.Name } : null
    });
}).WithName("GetGame");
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