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
        var validation = IsShipValid(newShip);

        if (validation != AddShipResult.Success)
            return (int)validation;

        Ships.Add(newShip);

        return (int)AddShipResult.Success;
    }

    private AddShipResult IsShipValid(Ship newShip)
    {
        // Type darf nicht doppelt vorkommen
        if (Ships.Any(s => s.Type == newShip.Type))
            return AddShipResult.ErrorTypeDuplicate;

        // Schiff darf keine anderen Schiffe berühren oder überlappen
        foreach (var ship in Ships)
        {
            if (newShip.CollidesOrTouches(ship))
                return AddShipResult.ErrorCollision;
        }

        return AddShipResult.Success;
    }
}