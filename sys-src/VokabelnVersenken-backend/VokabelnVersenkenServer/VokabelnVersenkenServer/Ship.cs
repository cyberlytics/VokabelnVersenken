namespace VokabelnVersenkenServer;

enum ShipType
{
    PatrolBoat,
    Submarine,
    Destroyer,
    Battleship,
    Carrier
}

public class Ship
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Type { get; set; }
    public Ship(int type, int x, int y)
    {
        Type = type;
        X = x;
        Y = y;
    }
}