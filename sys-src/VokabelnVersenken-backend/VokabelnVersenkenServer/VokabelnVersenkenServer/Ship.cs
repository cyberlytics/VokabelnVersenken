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
    public char Orientation { get; set; } //v und h
    public int Length
    {
        get
        {
            return Type switch
            {
                (int)ShipType.Carrier => 5,
                (int)ShipType.Battleship => 4,
                (int)ShipType.Destroyer => 3,
                (int)ShipType.Submarine => 3,
                (int)ShipType.PatrolBoat => 2,
                _ => throw new Exception()
            };
        }
    }

    public Ship(int type, int x, int y, char orientation)
    {
        Type = type;
        X = x;
        Y = y;
        Orientation = orientation;
    }

    // Gibt alle Felder zurück, die das Schiff belegt
    public IEnumerable<(int x, int y)> GetCells()
    {
        for (int i = 0; i < Length; i++)
        {
            yield return Orientation == 'h'
                ? (X + i, Y)
                : (X, Y + i);
        }
    }

    // Gibt alle Felder zurück, die das Schiff berührt (inkl. Rand)
    public IEnumerable<(int x, int y)> GetTouchArea()
    {
        foreach (var (x, y) in GetCells())
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    yield return (x + dx, y + dy);
                }
            }
        }
    }

    // Prüft Überlappung oder Berührung
    public bool CollidesOrTouches(Ship other)
    {
        var myArea = GetTouchArea().ToHashSet();
        var otherCells = other.GetCells();

        return otherCells.Any(c => myArea.Contains(c));
    }
}