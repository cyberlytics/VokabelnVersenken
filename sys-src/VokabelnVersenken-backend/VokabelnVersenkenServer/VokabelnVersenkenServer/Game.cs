namespace VokabelnVersenkenServer;

enum Status
{
    Initialized,
    WaitingForPlayer,
    Running,
    Finished
}
public class Game
{
    public int Id { get; set; }
    public int Status { get; set; }
    public int BoardSizeX { get; set; }
    public int BoardSizeY { get; set; }
    public Player PlayerA { get; set; }
    public Player PlayerB { get; set; }

    public Game(int id)
    {
        Id = id;
        Status = (int) VokabelnVersenkenServer.Status.Initialized;
        BoardSizeX = 10;
        BoardSizeY = 10;
    }

    public int addShip(int playerId, Ship newShip)
    {
        if (newShip.X + ((newShip.Orientation == 'h') ? newShip.Length : 0) >= BoardSizeX &&
            newShip.Y + ((newShip.Orientation == 'h') ? 0 : newShip.Length) >= BoardSizeY)
            return -1;

        Player actPlayer = (PlayerA.Id == playerId) ? PlayerA : (PlayerB.Id == playerId) ? PlayerB : null;

        if (actPlayer == null) return -1;

        int retAddShip = actPlayer.AddShip(newShip);

        return retAddShip;
    }
}