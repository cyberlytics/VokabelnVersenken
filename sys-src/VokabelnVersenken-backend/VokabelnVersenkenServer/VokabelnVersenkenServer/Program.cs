using Microsoft.EntityFrameworkCore;
using VokabelnVersenkenServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<VokabelnContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Swagger to test the API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "VokabelnVersenken";
    config.Title = "VokabelnVersenken API";
    config.Version = "1.0.0";
});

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
    
    // Enable Swagger
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "VokabelnVersenken API";
        config.Path = "/swagger";
        config.DocumentPath = "/swagger/{documentName}/swagger.json";
        config.DocExpansion = "list";
    });
}

// ========== ÄNDERUNG HEUTE: CORS-Middleware aktivieren ==========
// Muss VOR UseHttpsRedirection() kommen, damit CORS-Header gesetzt werden.
// ===================================================================
app.UseCors("AllowLocal");
app.UseHttpsRedirection();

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

    game.Status = (int)Game.GameStatus.WaitingForPlayerPrivate;
    
    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, status = game.Status.ToString()});
}).WithName("CreateGame");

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
 * Shoot at the enemy
 */
app.MapGet("/Shoot", (int gameId, int playerId, int turn, int x, int y) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }
    // check which player is asking
    Player player, enemy;
    if (game.PlayerA.Id == playerId) {player = game.PlayerA; enemy = game.PlayerB; }
    else if (game.PlayerB.Id == playerId) {player = game.PlayerB; enemy = game.PlayerA; }
    // return error message if player does not exist in this game
    else
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The Provided player ID does not exist for this game."));
    }

    // update the shots map
    int[]? shots = player.UpdateShots(x, y, game.BoardSizeX);
    if (shots == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_INVALID_COORDINATES", "The Provided Coordinates are either out of bounds or the field has already been fired upon."));
    }

    // check which enemy ships are hit/sunken
    int[] board = enemy.CheckForHits(shots, game.BoardSizeX);
    
    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, turn = player.Turn, board});
    
}).WithName("Shoot");

/*
 * Get all the shots of the enemy
 */
app.MapGet("/GetEnemyShots", (int gameId, int playerId, int turn) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }
    // check which player is asking
    Player enemy;
    if (game.PlayerA.Id == playerId) {enemy = game.PlayerB; }
    else if (game.PlayerB.Id == playerId) {enemy = game.PlayerA; }
    // return error message if player does not exist in this game
    else
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The Provided player ID does not exist for this game."));
    }
    
    return new Response(Response.ResponseStatus.Success, new {user_id = playerId, game_id = gameId, enemy_shots = enemy.Shots});
}).WithName("GetEnemyShots");

/*
 * Get a vocabulary question
 */
app.MapGet("/GetVocabularyQuestion", (int gameId, int playerId) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }
    // check which player is asking
    Player player;
    if (game.PlayerA.Id == playerId) {player =  game.PlayerA; }
    else if (game.PlayerB.Id == playerId) {player =  game.PlayerB; }
    // return error message if player does not exist in this game
    else
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The Provided player ID does not exist for this game."));
    }
    
    // TBD get vocabulary from database

    string question = "Baum";
    string[] answers = { "tree", "car", "train" }; // first entry is the correct answer
    
    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, question, answers });
}).WithName("GetVocabularyQuestion");

/*
 * Get the name of a specific player
 */
app.MapGet("/GetPlayerName", (int gameId, int playerId) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }
    // check which player is asking
    Player player;
    if (game.PlayerA.Id == playerId) {player =  game.PlayerA; }
    else if (game.PlayerB.Id == playerId) {player =  game.PlayerB; }
    // return error message if player does not exist in this game
    else
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The Provided player ID does not exist for this game."));
    }

    return new Response(Response.ResponseStatus.Success, new {user_id = player.Id, game_id = game.Id, player_name = player.Name});
}).WithName("GetPlayerName");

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
    Ship newShip = new Ship(type, x, y, orientation);
    int retAddShip = vokab.AddShip(gameId, playerId, newShip);

    switch ((AddShipResult)retAddShip)
    {
        case AddShipResult.Success:
            return new Response(
                Response.ResponseStatus.Success,
                new
                {
                    game_id = gameId,
                    player_id = playerId,
                    ship = newShip
                }
            );
        case AddShipResult.ErrorGameNotFound:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The provided game ID does not exist."));
        case AddShipResult.ErrorPlayerNotFound:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The specified player does not belong to the game."));
        case AddShipResult.ErrorInvalidType:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_INVALID_TYPE", "The provided ship type is invalid."));
        case AddShipResult.ErrorInvalidOrientation:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_INVALID_ORIENTATION", "Orientation must be 'h' or 'v'."));
        case AddShipResult.ErrorOutOfBounds:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_OUT_OF_BOUNDS", "Ship would be out of board bounds."));
        case AddShipResult.ErrorPlayerReady:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_READY", "Player has already confirmed placement."));
        case AddShipResult.ErrorTypeDuplicate:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_TYPE_DUPLICATE", "A ship of the same type has already been placed."));
        case AddShipResult.ErrorCollision:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_COLLISION", "Ship would overlap or touch an existing ship."));
        default:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_INVALID_SHIP", "The ship placement is invalid."));
    }
})
.WithName("AddShip");

/*
 * Confirm ship placement
 */
app.MapGet("/ConfirmPlacement", (int gameId, int playerId) =>
{
    int result = vokab.ConfirmPlacement(gameId, playerId);

    switch ((Game.ConfirmPlacementResult)result)
    {
        case Game.ConfirmPlacementResult.Success:
            {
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
            }

        case Game.ConfirmPlacementResult.ErrorGameNotFound:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The provided game ID does not exist."));
        case Game.ConfirmPlacementResult.ErrorPlayerNotFound:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The specified player does not belong to this game."));
        case Game.ConfirmPlacementResult.ErrorNotEnoughShips:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_NOT_ENOUGH_SHIPS", "Not all required ships have been placed."));
        case Game.ConfirmPlacementResult.ErrorMissingShipTypes:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_MISSING_SHIP_TYPES", "All ship types must be placed exactly once."));
        default:
            return new Response(Response.ResponseStatus.Error, new Error("ERROR_CONFIRM_PLACEMENT", "An unknown error occurred while confirming ship placement."));
    }
})
.WithName("ConfirmPlacement");

app.Run();