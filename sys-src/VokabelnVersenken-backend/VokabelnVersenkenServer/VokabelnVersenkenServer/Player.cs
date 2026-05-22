namespace VokabelnVersenkenServer;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Turn { get; set; }
    public List<Ship> Ships { get; set; }
    public int[] Shots { get; set; }

    public Player(int id, string name, int boardSize)
    {
        Id = id;
        Name = name;
        Turn = 0;
        Shots = new int[boardSize];
    }

    public int AddShip(int type, int x, int y)
    {
        Ships.Add(new Ship(type, x, y));
        return 0;
    }
}