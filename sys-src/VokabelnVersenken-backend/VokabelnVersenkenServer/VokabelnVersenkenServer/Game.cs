namespace VokabelnVersenkenServer;

public enum AddShipResult
{
    Success = 1,
    ErrorGameNotFound = -1,
    ErrorPlayerNotFound = -2,
    ErrorInvalidOrientation = -3,
    ErrorOutOfBounds = -4,
    ErrorPlayerReady = -5,
    ErrorInvalidType = -6,
    ErrorTypeDuplicate = -7,
    ErrorCollision = -8
}

public class Game
{
    public enum ConfirmPlacementResult
    {
        Success = 1,
        ErrorGameNotFound = -1,
        ErrorPlayerNotFound = -2,
        ErrorNotEnoughShips = -3,
        ErrorMissingShipTypes = -4
    }

    public enum GameStatus
    {
        Initialized,
        WaitingForPlayer,
        WaitingForPlayerPrivate,
        Running,
        Finished
    }
    public int Id { get; set; }
    public int Status { get; set; }
    public int BoardSizeX { get; set; }
    public int BoardSizeY { get; set; }
    public Player PlayerA { get; set; }
    public Player PlayerB { get; set; }

    /*
     * Constructor
     */
    public Game(int id)
    {
        Id = id;
        Status = (int)VokabelnVersenkenServer.Game.GameStatus.Initialized;
        BoardSizeX = 10;
        BoardSizeY = 10;
    }

    /*
     * Add a ship to a players board
     */
    public int AddShip(int playerId, Ship newShip)
    {
        // Validate ship type
        if (!Enum.IsDefined(typeof(ShipType), newShip.Type))
            return (int)AddShipResult.ErrorInvalidType;

        // Validate orientation
        if (newShip.Orientation != 'h' && newShip.Orientation != 'v')
        {
            return (int)AddShipResult.ErrorInvalidOrientation;
        }

        // Validate bounds
        if (newShip.X < 0 || newShip.Y < 0 ||
            newShip.X + (newShip.Orientation == 'h' ? newShip.Length - 1 : 0) >= BoardSizeX ||
            newShip.Y + (newShip.Orientation == 'v' ? newShip.Length - 1 : 0) >= BoardSizeY)
        {
            return (int)AddShipResult.ErrorOutOfBounds;
        }

        Player? actPlayer = PlayerA?.Id == playerId ? PlayerA : PlayerB?.Id == playerId ? PlayerB : null;

        if (actPlayer == null)
        {
            return (int)AddShipResult.ErrorPlayerNotFound;
        }

        if (actPlayer.Ready)
        {
            return (int)AddShipResult.ErrorPlayerReady;
        }

        int retAddShip = actPlayer.AddShip(newShip);

        return retAddShip;
    }

    /*
     * Confirm the ship placement for a player
     */
    public int ConfirmPlacement(int playerId)
    {
        Player? player =
            PlayerA?.Id == playerId ? PlayerA :
            PlayerB?.Id == playerId ? PlayerB :
            null;

        if (player == null)
            return (int)ConfirmPlacementResult.ErrorPlayerNotFound;

        // required number of ships equals number of ship types
        int requiredShips = Enum.GetValues(typeof(ShipType)).Length;

        if (player.Ships.Count != requiredShips)
            return (int)ConfirmPlacementResult.ErrorNotEnoughShips;

        // Check that all ship types are present exactly once
        var expectedTypes = new HashSet<int>(Enum.GetValues(typeof(ShipType)).Cast<int>());
        var placedTypes = new HashSet<int>(player.Ships.Select(s => s.Type));

        if (!expectedTypes.SetEquals(placedTypes))
            return (int)ConfirmPlacementResult.ErrorMissingShipTypes;

        player.Ready = true;

        if (PlayerA != null &&
            PlayerB != null &&
            PlayerA.Ready &&
            PlayerB.Ready)
        {
            Status = (int)GameStatus.Running;
        }

        return (int)ConfirmPlacementResult.Success;
    }
}