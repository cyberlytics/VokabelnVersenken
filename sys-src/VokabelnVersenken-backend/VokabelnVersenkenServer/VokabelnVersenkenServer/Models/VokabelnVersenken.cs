using static VokabelnVersenkenServer.Game;

namespace VokabelnVersenkenServer;

public class VokabelnVersenken
{
    public List<Game> Games { get; set; } // List of all currently active games
    public int GameIdCounter { get; set; } // Counter for game ID
    public int PlayerIdCounter { get; set; } // Counter for player ID

    /*
     * Constructor
     */
    public VokabelnVersenken()
    {
        Games = new List<Game>();
        GameIdCounter = 0;
        PlayerIdCounter = 0;
    }

    /*
     * Create a new game
     */
    public Game AddGame()
    {
        Game game = new Game(GameIdCounter);
        Games.Add(game);
        GameIdCounter++;
        return game;
    }

    /*
     * Add a player to a game
     */
    public Player? AddPlayer(int gameId, string playerName)
    {
        // find game with correct ID
        Game? game = Games.Find(g => g.Id == gameId);
        // check if game was found
        if (game != null)
        {
            // game is initialized but does not have any players
            if (game.Status == (int)Game.GameStatus.Initialized)
            {
                game.PlayerA = new Player(PlayerIdCounter, playerName, game.BoardSizeX * game.BoardSizeY);
                game.Status = (int)Game.GameStatus.WaitingForPlayer;
                PlayerIdCounter++;
                return game.PlayerA;
            }
            // game is initialized and waiting for second player
            else if (game.Status == (int)Game.GameStatus.WaitingForPlayer ||
                game.Status == (int)Game.GameStatus.WaitingForPlayerPrivate)
            {
                game.PlayerB = new Player(PlayerIdCounter, playerName, game.BoardSizeX * game.BoardSizeY);
                game.Status = (int)Game.GameStatus.Running;
                PlayerIdCounter++;
                return game.PlayerB;
            }
        }
        return null;
    }

    /*
     * Add a ship to a players board
     */
    public int AddShip(int gameId, int playerId, Ship newShip)
    {
        Game? game = Games.Find(g => g.Id == gameId);

        if (game == null)
            return (int)AddShipResult.ErrorGameNotFound;

        return game.AddShip(playerId, newShip);
    }

    /*
     * Confirm the ship placement for a player
     */
    public int ConfirmPlacement(int gameId, int playerId)
    {
        Game? game = Games.Find(g => g.Id == gameId);

        if (game == null)
            return (int)ConfirmPlacementResult.ErrorGameNotFound;

        return game.ConfirmPlacement(playerId);
    }

    // Persist game results when the game finished and update scoreboard entries
    public void PersistGameResult(Game game, VokabelnContext db)
    {
        if (game == null || game.Status != (int)Game.GameStatus.Finished || game.WinnerId == null)
            return;

        var players = new List<Player>();
        if (game.PlayerA != null) players.Add(game.PlayerA);
        if (game.PlayerB != null) players.Add(game.PlayerB);

        foreach (var p in players)
        {
            var gr = new GameResult
            {
                PlayerName = p.Name,
                PlayerId = p.Id,
                Won = p.Id == game.WinnerId,
                Moves = p.Turn,
                ShotsFired = p.ShotsFired,
                ShotsHit = p.ShotsHit,
                VocabularyQuestions = p.VocabularyQuestions,
                VocabularyCorrect = p.VocabularyCorrect,
                ShipsSunk = p.ShipsSunk,
                PlayedAt = DateTime.UtcNow
            };

            db.GameResults.Add(gr);

            var entry = db.ScoreboardEntries.FirstOrDefault(s => s.PlayerName == p.Name);
            if (entry == null)
            {
                entry = new ScoreboardEntry
                {
                    PlayerName = p.Name,
                    GamesPlayed = 1,
                    GamesWon = gr.Won ? 1 : 0,
                    GamesLost = gr.Won ? 0 : 1,
                    TotalMoves = gr.Moves,
                    VocabularyQuestions = gr.VocabularyQuestions,
                    VocabularyCorrect = gr.VocabularyCorrect,
                    ShotsFired = gr.ShotsFired,
                    ShotsHit = gr.ShotsHit,
                    ShipsSunk = gr.ShipsSunk
                };
                db.ScoreboardEntries.Add(entry);
            }
            else
            {
                entry.GamesPlayed += 1;
                if (gr.Won) entry.GamesWon += 1; else entry.GamesLost += 1;
                entry.TotalMoves += gr.Moves;
                entry.VocabularyQuestions += gr.VocabularyQuestions;
                entry.VocabularyCorrect += gr.VocabularyCorrect;
                entry.ShotsFired += gr.ShotsFired;
                entry.ShotsHit += gr.ShotsHit;
                entry.ShipsSunk += gr.ShipsSunk;
            }
        }

        db.SaveChanges();
    }
}