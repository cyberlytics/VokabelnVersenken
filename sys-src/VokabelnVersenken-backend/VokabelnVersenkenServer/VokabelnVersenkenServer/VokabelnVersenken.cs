using static VokabelnVersenkenServer.Game;

namespace VokabelnVersenkenServer;

public class VokabelnVersenken
{
    public List<Game> Games { get; set; }
    public int GameIdCounter { get; set; }
    public int PlayerIdCounter { get; set; }

    public VokabelnVersenken()
    {
        Games = new List<Game>();
        GameIdCounter = 0;
        PlayerIdCounter = 0;
    }

    public Game AddGame()
    {
        Game game = new Game(GameIdCounter);
        Games.Add(game);
        GameIdCounter++;
        return game;
    }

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

    public int addShip(int gameId, int playerId, Ship newShip)
    {
        Game? game = Games.Find(g => g.Id == gameId);

        if (game == null)
            return (int)AddShipResult.ErrorGameNotFound;

        return game.addShip(playerId, newShip);
    }

    public int ConfirmPlacement(int gameId, int playerId)
    {
        Game? game = Games.Find(g => g.Id == gameId);

        if (game == null)
            return (int)ConfirmPlacementResult.ErrorGameNotFound;

        return game.ConfirmPlacement(playerId);
    }
}