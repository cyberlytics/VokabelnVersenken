namespace VokabelnVersenkenServer;

public class Game
{
    public enum GameStatus
    {
        Initialized,
        WaitingForPlayer,
        Running,
        Finished
    }
    public int Id { get; set; }
    public int Status { get; set; }
    public int BoardSizeX { get; set; }
    public int BoardSizeY { get; set; }
    public Player PlayerA { get; set; }
    public Player PlayerB { get; set; }

    public Game(int id)
    {
        Id = id;
        Status = (int) VokabelnVersenkenServer.Game.GameStatus.Initialized;
        BoardSizeX = 10;
        BoardSizeY = 10;
    }

    public int addShip(int playerId, Ship newShip)
    {
        if (newShip.Orientation != 'h' && newShip.Orientation != 'v')
        {
            return -1;
        }

        if (newShip.X + (newShip.Orientation == 'h' ? newShip.Length - 1 : 0) >= BoardSizeX ||
                newShip.Y + (newShip.Orientation == 'v' ? newShip.Length - 1 : 0) >= BoardSizeY ||
                newShip.X < 0 || newShip.Y < 0)
            {
                return -1;
            }

        Player? actPlayer = PlayerA?.Id == playerId ? PlayerA : PlayerB?.Id == playerId ? PlayerB : null;

        if (actPlayer == null || actPlayer.Ready)
        {
            return -1;
        }


        int retAddShip = actPlayer.AddShip(newShip);

        return retAddShip;
    }

    public int ConfirmPlacement(int playerId)
    {
        Player? player =
            PlayerA?.Id == playerId ? PlayerA :
            PlayerB?.Id == playerId ? PlayerB :
            null;

        if (player == null)
            return -1;

        if (player.Ships.Count != 5)
            return -1;

        player.Ready = true;

        if (PlayerA != null &&
            PlayerB != null &&
            PlayerA.Ready &&
            PlayerB.Ready)
        {
            Status = (int)GameStatus.Running;
        }

        return 1;
    }
}