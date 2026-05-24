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
    
    public Player AddPlayer(int gameId, string playerName)
    {
        Game game = Games.Find(g => g.Id == gameId);
        if (game != null)
        {
            if (game.Status == (int)Status.Initialized)
            {
                game.PlayerA = new Player(PlayerIdCounter, playerName, game.BoardSizeX *  game.BoardSizeY);
                game.Status = (int)Status.WaitingForPlayer;
                PlayerIdCounter++;
                return game.PlayerA;
            }
            else if (game.Status == (int)Status.WaitingForPlayer)
            {
                game.PlayerB = new Player(PlayerIdCounter, playerName, game.BoardSizeX *  game.BoardSizeY);
                game.Status = (int)Status.Running;
                PlayerIdCounter++;
                return game.PlayerB;
            }
        }
        return null;
    }

    public int addShip(int gameId, int playerId, Ship newShip)
    {
        Game game = Games.Find(g => g.Id == gameId);
        if (game != null)
        {
            int retAddShip = game.addShip(playerId, newShip);
            return retAddShip;
        }
        return -1;
    }
}