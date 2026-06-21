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
    // id of player who currently may perform actions
    public int CurrentTurnPlayerId { get; set; } = -1;
    // id of the winner when game finished
    public int? WinnerId { get; set; } = null;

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

    // Returns the player instance for given id or null
    public Player? GetPlayerById(int playerId)
    {
        if (PlayerA != null && PlayerA.Id == playerId) return PlayerA;
        if (PlayerB != null && PlayerB.Id == playerId) return PlayerB;
        return null;
    }

    // Check if it is given player's turn
    public bool IsPlayerTurn(int playerId)
    {
        return CurrentTurnPlayerId == playerId;
    }

    // Switch turn to opponent of current turn player
    public void SwitchTurnToOpponent()
    {
        if (PlayerA == null || PlayerB == null) return;
        if (CurrentTurnPlayerId == PlayerA.Id) CurrentTurnPlayerId = PlayerB.Id;
        else CurrentTurnPlayerId = PlayerA.Id;
    }

    // End the turn for playerId and switch to opponent. Increments player's move counter.
    public (bool Success, string? Error) EndTurn(int playerId)
    {
        var player = GetPlayerById(playerId);
        if (player == null) return (false, "Player not found");
        if (!IsPlayerTurn(playerId)) return (false, "Not player's turn");

        player.Turn++;
        SwitchTurnToOpponent();
        return (true, null);
    }

    // Process a shot by playerId at coordinates x,y.
    // Returns success flag, optional error message, resulting enemy board, whether game ended and winner id.
    public (bool Success, string? Error, int[]? Board, bool GameEnded, int? WinnerId) ProcessShot(int playerId, int x, int y)
    {
        if (!IsPlayerTurn(playerId)) return (false, "Not player's turn", null, false, null);

        var shooter = GetPlayerById(playerId);
        var enemy = PlayerA != null && PlayerA.Id == playerId ? PlayerB : PlayerA;

        if (shooter == null || enemy == null) return (false, "Player or enemy not found", null, false, null);

        shooter.VocabularyCorrect++;

        int[]? shots = shooter.UpdateShots(x, y, BoardSizeX);
        if (shots == null) return (false, "Invalid coordinates or already shot", null, false, null);

        // increment shots fired
        shooter.ShotsFired++;

        // check hits and sunken ships
        int[] board = enemy.CheckForHits(shots, BoardSizeX);

        // determine if this shot was a hit
        var cell = board[y * BoardSizeX + x];
        if (cell == (int)FieldStatus.Hit || cell >= (int)FieldStatus.SunkenPatrolBoat)
        {
            shooter.ShotsHit++;
        }

        // count how many enemy ships are fully sunk now
        int sunkShipsNow = 0;
        foreach (var ship in enemy.Ships)
        {
            bool sunk = true;
            foreach (var c in ship.GetCells())
            {
                if (board[c.y * BoardSizeX + c.x] < (int)FieldStatus.SunkenPatrolBoat)
                {
                    sunk = false; break;
                }
            }
            if (sunk) sunkShipsNow++;
        }

        shooter.ShipsSunk = sunkShipsNow;

        // increment move counter
        shooter.Turn++;

        // switch turn to opponent
        SwitchTurnToOpponent();

        // check for game end
        if (sunkShipsNow == enemy.Ships.Count)
        {
            Status = (int)GameStatus.Finished;
            WinnerId = shooter.Id;
            return (true, null, board, true, shooter.Id);
        }

        return (true, null, board, false, null);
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
            // Set the first turn to PlayerA when both players have confirmed
            CurrentTurnPlayerId = PlayerA.Id;
        }

        return (int)ConfirmPlacementResult.Success;
    }
}