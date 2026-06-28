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

// ========== CHANGE TODAY: CORS configuration ==========
// Reason: Frontend (Vite Dev-Server) runs on a different port (5173/5174/3000)
//         and browsers block cross-origin requests without CORS headers.
//         This policy allows requests from the local frontend to the backend.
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

// Seed data initialization.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<VokabelnContext>();

    context.Database.Migrate(); // apply migrations
    SeedData.Initialize(context);
}

// ========== CHANGE TODAY: enable CORS middleware ==========
// Must run BEFORE UseHttpsRedirection() so CORS headers are applied.
// ===================================================================
app.UseCors("AllowLocal");
app.UseHttpsRedirection();

VokabelnVersenken vokab = new VokabelnVersenken(); // in-memory game manager

/*
 * Join an existing game if available, otherwise create a new game
 */
app.MapGet("/PlayGame", PlayGame).WithName("PlayGame");

Response PlayGame(string name)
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
}

/*
 * Join an existing game
 */
app.MapGet("/JoinGame", JoinGame).WithName("JoinGame");

Response JoinGame(int gameId, string name)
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
}

/*
 * Create a new game
 */
app.MapGet("/CreateGame", CreateGame).WithName("CreateGame");

Response CreateGame(string name)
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
}

/*
 * Get a vocabulary question
 */
app.MapGet("/GetVocabularyQuestion", async (int gameId, int playerId, VokabelnContext db) =>
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);

    if (game == null)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_GAME_NOT_FOUND",
                "The provided game ID does not exist."
            )
        );
    }

    // determine which player is requesting the question
    Player player;
    if (game.PlayerA != null && game.PlayerA.Id == playerId)
    {
        player = game.PlayerA;
    }
    else if (game.PlayerB != null && game.PlayerB.Id == playerId)
    {
        player = game.PlayerB;
    }
    else
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_PLAYER_NOT_FOUND",
                "The provided player ID does not exist for this game."
            )
        );
    }

    if (game.Status == (int)Game.GameStatus.Finished)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_FINISHED", "The game is already finished."));
    }

    if (game.CurrentTurnPlayerId != player.Id)
    {
        return new Response(
            Response.ResponseStatus.Error,
            new Error(
                "ERROR_NOT_PLAYER_TURN",
                "It's not the turn of the provided player ID."
            )
        );
    }

    player.VocabularyQuestions++;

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
app.MapGet("/GetError", GetError).WithName("GetError");

Response GetError()
{
    return new Response(Response.ResponseStatus.Error, new Error("ERROR_TEST", "This is a test error."));
}

/*
 * Shoot at the enemy
 */
app.MapGet("/Shoot", Shoot).WithName("Shoot");

Response Shoot(int gameId, int playerId, /*int turn,*/ int x, int y)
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

    if (game.Status == (int)Game.GameStatus.Finished)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_FINISHED", "The game is already finished."));
    }
    
    var result = game.ProcessShot(playerId, x, y);

    if (!result.Success)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_SHOOT", result.Error));
    }

    if (result.GameEnded)
    {
        // persist results to DB
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VokabelnContext>();
            vokab.PersistGameResult(game, db);
        }

        return new Response(Response.ResponseStatus.Success, new { user_id = player.Id, game_id = game.Id, turn = player.Turn, board = result.Board, game_finished = true, winner = result.WinnerId });
    }

    return new Response(Response.ResponseStatus.Success, new { user_id = player.Id, game_id = game.Id, turn = player.Turn, board = result.Board });
    
}

/*
 * Get all the shots of the enemy
 */
app.MapGet("/GetEnemyShots", GetEnemyShots).WithName("GetEnemyShots");

Response GetEnemyShots(int gameId, int playerId, int turn)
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
}

/*
 * Get game result for a player
 */
app.MapGet("/GetGameResult", GetGameResult).WithName("GetGameResult");

Response GetGameResult(int gameId, int playerId, string name, VokabelnContext db)
{
    // check if game exists
    Game? game = vokab.Games.Find(g => g.Id == gameId);

    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The provided game ID does not exist."));
    }

    // check if player exists in this game
    if (game.PlayerA == null || game.PlayerB == null || (game.PlayerA.Id != playerId && game.PlayerB.Id != playerId))
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_PLAYER_NOT_FOUND", "The provided player ID does not exist for this game."));
    }

    // Check if game is finished
    if (game.Status != (int)Game.GameStatus.Finished)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FINISHED", "The game is not finished yet."));
    }

    var gameResult = db.GameResults
        .Where(g => g.PlayerId == playerId && g.PlayerName == name)
        .OrderByDescending(g => g.PlayedAt)
        .FirstOrDefault();

    if (gameResult == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_RESULT_NOT_FOUND", "No game result found for this player."));
    }

    return new Response(Response.ResponseStatus.Success, gameResult);
}

/*
 * Get scoreboard entry for a player name
 */
app.MapGet("/GetScoreboardEntry", GetScoreboardEntry).WithName("GetScoreboardEntry");

Response GetScoreboardEntry(string name, VokabelnContext db)
{
    var entry = db.ScoreboardEntries.FirstOrDefault(s => s.PlayerName == name);
    if (entry == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_SCOREBOARD_NOT_FOUND", "No scoreboard entry found for this player."));
    }

    return new Response(Response.ResponseStatus.Success, entry);
}

/*
 * Get the name of a specific player
 */
app.MapGet("/GetPlayerName", GetPlayerName).WithName("GetPlayerName");

Response GetPlayerName(int gameId, int playerId)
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
}

/*
 * Get game info / status
 */
app.MapGet("/GetGame", GetGame).WithName("GetGame");

Response GetGame(int gameId)
{
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The Provided game ID does not exist."));
    }

    return new Response(Response.ResponseStatus.Success, new {
        game_id = game.Id,
        status = game.Status,
        current_turn_player = game.CurrentTurnPlayerId,
        winner = game.WinnerId,
        playerA = game.PlayerA != null ? new { id = game.PlayerA.Id, name = game.PlayerA.Name } : null,
        playerB = game.PlayerB != null ? new { id = game.PlayerB.Id, name = game.PlayerB.Name } : null
    });
}

/*
 * Get current turn info for a game
 */
app.MapGet("/GetTurn", GetTurn).WithName("GetTurn");

Response GetTurn(int gameId)
{
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The provided game ID does not exist."));
    }

    return new Response(Response.ResponseStatus.Success, new
    {
        current_turn = game.CurrentTurnPlayerId,
        status = game.Status,
        winner = game.WinnerId
    });
}

/*
 * Place a new Ship
 */
app.MapGet("/AddShip", AddShip).WithName("AddShip");

Response AddShip(int gameId, int playerId, int type, int x, int y, char orientation)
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
}

/*
 * Confirm ship placement
 */
app.MapGet("/ConfirmPlacement", ConfirmPlacement).WithName("ConfirmPlacement");

Response ConfirmPlacement(int gameId, int playerId)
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
                        game_status = game?.Status,
                        current_turn_player = game?.CurrentTurnPlayerId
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
}

/*
 * End the current player's turn and switch to opponent
 */
app.MapGet("/EndTurn", EndTurn).WithName("EndTurn");

Response EndTurn(int gameId, int playerId)
{
    Game? game = vokab.Games.Find(g => g.Id == gameId);
    if (game == null)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_GAME_NOT_FOUND", "The provided game ID does not exist."));
    }

    var res = game.EndTurn(playerId);
    if (!res.Success)
    {
        return new Response(Response.ResponseStatus.Error, new Error("ERROR_END_TURN", res.Error));
    }

    return new Response(Response.ResponseStatus.Success, new { game_id = gameId, current_turn_player = game.CurrentTurnPlayerId });
}

app.Run();