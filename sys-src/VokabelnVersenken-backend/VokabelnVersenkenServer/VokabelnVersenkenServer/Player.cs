namespace VokabelnVersenkenServer;

public enum FieldStatus
{
    Water,
    Shot,
    Hit,
    SunkenPatrolBoat,
    SunkenSubmarine,
    SunkenDestroyer,
    SunkenBattleship,
    SunkenCarrier
}

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Turn { get; set; }
    public List<Ship> Ships { get; set; }
    public bool Ready { get; set; }
    public int[] Shots { get; set; }

    /*
     * Constructor
     */
    public Player(int id, string name, int boardSize)
    {
        Id = id;
        Name = name;
        Turn = 0;

        Ships = new List<Ship>();

        Ready = false;

        Shots = new int[boardSize];
    }

    /*
     * Update the hit map with the new shot
     */
    public int[]? UpdateShots(int x, int y, int boardSizeX)
    {
        if (Shots[y * boardSizeX + x] == (int)FieldStatus.Water)
        {
            Shots[y * boardSizeX + x] = (int)FieldStatus.Shot;
            return Shots;
        }
        return null;
    }

    /*
     * Check which shots are hits and if a ship is sunken
     */
    public int[] CheckForHits(int[] shots, int boardSizeX)
    {
        foreach (Ship ship in Ships)
        {
            int hits = 0;
            var fields = ship.GetCells();
            // check for each field a ship occupies if it was hit and count the hits
            foreach (var field in fields)
            {
                if (shots[field.y * boardSizeX + field.x] == (int)FieldStatus.Shot)
                {
                    shots[field.y * boardSizeX + field.x] =  (int)FieldStatus.Hit;
                    hits++;
                }
                else if (shots[field.y * boardSizeX + field.x] == (int)FieldStatus.Hit)
                {
                    hits++;
                }
            }

            // check if whole ship was hit and mark it as sunken
            if (hits == ship.Length)
            {
                foreach (var field in fields)
                {
                    shots[field.y * boardSizeX + field.x] = ship.Type + 3;
                }
            }
        }
        return shots;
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