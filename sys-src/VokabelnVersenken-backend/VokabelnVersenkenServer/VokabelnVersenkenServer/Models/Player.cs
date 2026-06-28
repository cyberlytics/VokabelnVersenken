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
    // Statistics tracked per player during a game
    public int ShotsFired { get; set; }
    public int ShotsHit { get; set; }
    public int ShipsSunk { get; set; }
    public int VocabularyQuestions { get; set; }
    public int VocabularyCorrect { get; set; }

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
        ShotsFired = 0;
        ShotsHit = 0;
        ShipsSunk = 0;
        VocabularyQuestions = 0;
        VocabularyCorrect = 0;
    }

    /*
     * Update the hit map with the new shot
     */
    public int[]? UpdateShots(int x, int y, int boardSizeX)
    {
        if (x < 0 || x >= boardSizeX || y < 0 || y >= boardSizeX) return null;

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
        // Type must not appear twice
        if (Ships.Any(s => s.Type == newShip.Type))
            return AddShipResult.ErrorTypeDuplicate;

        // Ship must not touch or overlap other ships
        foreach (var ship in Ships)
        {
            if (newShip.CollidesOrTouches(ship))
                return AddShipResult.ErrorCollision;
        }

        return AddShipResult.Success;
    }
}