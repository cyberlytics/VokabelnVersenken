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
}