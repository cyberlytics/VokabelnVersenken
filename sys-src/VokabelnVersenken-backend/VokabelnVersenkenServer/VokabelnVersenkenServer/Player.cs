namespace VokabelnVersenkenServer;

public enum FieldStatus
{
    Water,
    Hit,
    SunkPatrolBoat,
    SunkSubmarine,
    SunkDestroyer,
    SunkBattleship,
    SunkCarrier
}

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Turn { get; set; }
    public List<Ship> Ships { get; set; }
    public bool Ready { get; set; }
    public int[] Shots { get; set; }

    public Player(int id, string name, int boardSize)
    {
        Id = id;
        Name = name;
        Turn = 0;

        Ships = new List<Ship>();

        Ready = false;

        Shots = new int[boardSize];
    }
    private int GetIndex(int x, int y, int boardWidth)
    {
        return y * boardWidth + x;
    }

    public int AddShip(Ship newShip)
    {
        if (!IsShipValid(newShip))
            return -1;

        Ships.Add(newShip);

        return 1;
    }

    private bool IsShipValid(Ship newShip)
    {
        // Type darf nicht doppelt vorkommen
        if (Ships.Any(s => s.Type == newShip.Type))
            return false;

        // Schiff darf keine anderen Schiffe berühren
        foreach (var ship in Ships)
        {
            if (newShip.CollidesOrTouches(ship))
                return false;
        }

        return true;
    }
}