namespace VokabelnVersenkenTest;

using VokabelnVersenkenServer;
using System.Net.Http.Json;
using System.Text.Json;

[TestFixture]
public class GameTests
{
    private Game _game;
    
    [SetUp]
    public void Setup()
    {
        _game = new Game(999);
    }

    [Test]
    public void GameCheckInitialized()
    {
        Assert.That(_game.Id, Is.EqualTo(999));
        Assert.That(_game.Status, Is.EqualTo((int)Game.GameStatus.Initialized));
        Assert.That(_game.BoardSizeX, Is.EqualTo(10));
        Assert.That(_game.BoardSizeY, Is.EqualTo(10));
    }
}

[TestFixture]
public class ErrorTests
{
    private Error _error;

    [SetUp]
    public void Setup()
    {
        _error = new Error("TEST_ERROR", "This is a test error.");
    }

    [Test]
    public void ErrorCheckInitialized()
    {
        Assert.That(_error.ErrorCode, Is.EqualTo("TEST_ERROR"));
        Assert.That(_error.ErrorMessage, Is.EqualTo("This is a test error."));
    }
}

[TestFixture]
public class ResponseErrorTests
{
    private Response _responseError;
    private dynamic payload;

    [SetUp]
    public void Setup()
    {
        payload = new Error("TEST_ERROR", "This is a test error.");
        _responseError = new Response(Response.ResponseStatus.Error, payload);
    }

    [Test]
    public void ResponseErrorCheckInitialized()
    {
        Assert.That(_responseError.Status, Is.EqualTo("error"));
        Assert.That(_responseError.Payload, Is.EqualTo(payload));
    }
}

[TestFixture]
public class ResponseSuccessTests
{
    private Response _responseSuccess;
    private dynamic payload;

    [SetUp]
    public void Setup()
    {
        payload = new { user_id = 0 };
        _responseSuccess = new Response(Response.ResponseStatus.Success, payload);
    }

    [Test]
    public void ResponseSuccessCheckInitialized()
    {
        Assert.That(_responseSuccess.Status, Is.EqualTo("success"));
        Assert.That(_responseSuccess.Payload, Is.EqualTo(payload));
    }
}

[TestFixture]
public class VocabularyTests
{
    private Vocabulary _vocabulary;

    [SetUp]
    public void Setup()
    {
        _vocabulary = new Vocabulary
        {
            Id = 0,
            GermanWord = "Baum",
            EnglishWord = "tree",
            WrongWord1 = "car",
            WrongWord2 = "sun"
        };
    }

    [Test]
    public void VocabularyCheckInitialized()
    {
        Assert.That(_vocabulary.Id, Is.EqualTo(0));
        Assert.That(_vocabulary.GermanWord, Is.EqualTo("Baum"));
        Assert.That(_vocabulary.EnglishWord, Is.EqualTo("tree"));
        Assert.That(_vocabulary.WrongWord1, Is.EqualTo("car"));
        Assert.That(_vocabulary.WrongWord2, Is.EqualTo("sun"));
    }
}

[TestFixture]
public class GameResultTests
{
    private GameResult _gameResult;

    [SetUp]
    public void Setup()
    {
        _gameResult = new GameResult
        {
            Id = 0,
            PlayerName = "PlayerName",
            PlayerId = 0,
            Won = true,
            Moves = 20,
            ShotsFired = 20,
            ShotsHit = 20,
            VocabularyQuestions = 20,
            VocabularyCorrect = 20,
            ShipsSunk = 5,
            PlayedAt = DateTime.UtcNow.Date
        };
    }

    [Test]
    public void GameResultCheckInitialized()
    {
        Assert.That(_gameResult.Id, Is.EqualTo(0));
        Assert.That(_gameResult.PlayerName, Is.EqualTo("PlayerName"));
        Assert.That(_gameResult.PlayerId, Is.EqualTo(0));
        Assert.That(_gameResult.Won, Is.EqualTo(true));
        Assert.That(_gameResult.Moves, Is.EqualTo(20));
        Assert.That(_gameResult.ShotsFired, Is.EqualTo(20));
        Assert.That(_gameResult.ShotsHit, Is.EqualTo(20));
        Assert.That(_gameResult.VocabularyQuestions, Is.EqualTo(20));
        Assert.That(_gameResult.VocabularyCorrect, Is.EqualTo(20));
        Assert.That(_gameResult.ShipsSunk, Is.EqualTo(5));
        Assert.That(_gameResult.PlayedAt, Is.EqualTo(DateTime.UtcNow.Date));
        Assert.That(_gameResult.VocabularyAccuracy, Is.EqualTo(100.0));
        Assert.That(_gameResult.ShotAccuracy, Is.EqualTo(100.0));
    }
}


[TestFixture]
public class ScoreboardEntryTests
{
    private ScoreboardEntry _scoreboardEntry;

    [SetUp]
    public void Setup()
    {
        _scoreboardEntry = new ScoreboardEntry
        {
            Id = 0,
            PlayerName = "PlayerName",
            GamesPlayed = 1,
            GamesWon = 1,
            GamesLost = 0,
            TotalMoves = 20,
            VocabularyQuestions = 20,
            VocabularyCorrect = 20,
            ShotsFired = 20,
            ShotsHit = 20,
            ShipsSunk = 5
        };
    }

    [Test]
    public void ScoreboardEntryCheckInitialized()
    {
        Assert.That(_scoreboardEntry.Id, Is.EqualTo(0));
        Assert.That(_scoreboardEntry.PlayerName, Is.EqualTo("PlayerName"));
        Assert.That(_scoreboardEntry.GamesPlayed, Is.EqualTo(1));
        Assert.That(_scoreboardEntry.GamesWon, Is.EqualTo(1));
        Assert.That(_scoreboardEntry.GamesLost, Is.EqualTo(0));
        Assert.That(_scoreboardEntry.TotalMoves, Is.EqualTo(20));
        Assert.That(_scoreboardEntry.VocabularyQuestions, Is.EqualTo(20));
        Assert.That(_scoreboardEntry.VocabularyCorrect, Is.EqualTo(20));
        Assert.That(_scoreboardEntry.ShotsFired, Is.EqualTo(20));
        Assert.That(_scoreboardEntry.ShotsHit, Is.EqualTo(20));
        Assert.That(_scoreboardEntry.ShipsSunk, Is.EqualTo(5));
        Assert.That(_scoreboardEntry.VocabularyAccuracy, Is.EqualTo(100.0));
        Assert.That(_scoreboardEntry.ShotAccuracy, Is.EqualTo(100.0));
    }
}

    [TestFixture]
public class PlayerTests
{
    private Player _player;

    [SetUp]
    public void Setup()
    {
        _player = new Player(999, "TestPlayer", 100);
    }
    
    [Test]
    public void PlayerCheckInitialized()
    {
        Assert.That(_player.Id, Is.EqualTo(999));
        Assert.That(_player.Name, Is.EqualTo("TestPlayer"));
        Assert.That(_player.Turn, Is.EqualTo(0));
        Assert.That(_player.Ships.GetType().Name, Is.EqualTo(typeof(List<Ship>).Name));
        Assert.That(_player.Ships.Count, Is.EqualTo(0));
        Assert.That(_player.Ready, Is.EqualTo(false));
        Assert.That(_player.Shots.GetType().Name, Is.EqualTo(typeof(int[]).Name));
        Assert.That(_player.Shots.Count, Is.EqualTo(100));
        Assert.That(_player.ShotsFired, Is.EqualTo(0));
        Assert.That(_player.ShotsHit, Is.EqualTo(0));
        Assert.That(_player.ShipsSunk, Is.EqualTo(0));
        Assert.That(_player.VocabularyQuestions, Is.EqualTo(0));
        Assert.That(_player.VocabularyCorrect, Is.EqualTo(0));
    }

    [TestCase(4, 7, 10)]
    [TestCase(9, 3, 10)]
    [TestCase(3, 0, 10)]
    [TestCase(0, 2, 10)]
    public void PlayerUpdateShots(int x, int y, int boardSizeX)
    {
        // Shoot at coordinates
        _player.UpdateShots(x, y, boardSizeX);
        Assert.That(_player.Shots[y * boardSizeX + x], Is.EqualTo(1));
        
        // Shoot at same coordinates again
        Assert.That(_player.UpdateShots(x, y, boardSizeX), Is.EqualTo(null));
    }

    [Test]
    public void PlayerCheckForHits()
    {
        // Add ship
        _player.Ships.Add(new Ship(2, 3, 3, 'v'));
        
        // Shoot at ship
        _player.UpdateShots(3, 3, 10);
        Assert.That(_player.CheckForHits(_player.Shots, 10)[33],  Is.EqualTo(2));
        
        // Sink ship
        _player.UpdateShots(3, 4, 10);
        _player.UpdateShots(3, 5, 10);
        int[] result = _player.CheckForHits(_player.Shots, 10);
        Assert.That(result[33],  Is.EqualTo(5));
        Assert.That(result[43],  Is.EqualTo(5));
        Assert.That(result[53],  Is.EqualTo(5));
    }

    [Test]
    public void PlayerAddShip()
    {
        // Add ship
        _player.AddShip(new Ship(2, 3, 3, 'v'));
        Assert.That(_player.Ships.Count, Is.EqualTo(1));
        
        Ship ship = _player.Ships[0];
        Assert.That(ship.X, Is.EqualTo(3));
        Assert.That(ship.Y, Is.EqualTo(3));
        Assert.That(ship.Type, Is.EqualTo(2));
        Assert.That(ship.Orientation, Is.EqualTo('v'));
        Assert.That(ship.Length, Is.EqualTo(3));
        
        // Add second ship of same type
        Assert.That(_player.AddShip(new Ship(2, 5, 5, 'v')), Is.EqualTo(-7));
        
        // Add ship touching first ship
        Assert.That(_player.AddShip(new Ship(1, 4, 3, 'h')), Is.EqualTo(-8));
        
        // Add ship on top of first ship
        Assert.That(_player.AddShip(new Ship(0, 3, 4, 'h')), Is.EqualTo(-8));
    }
}

[TestFixture]
public class VokabelnVersenkenTest
{
    private VokabelnVersenken _vokab;

    [SetUp]
    public void Setup()
    {
        _vokab = new VokabelnVersenken();
    }

    [Test]
    public void VokabelnVersenkenCheckInitialized()
    {
        Assert.That(_vokab.Games.GetType().Name, Is.EqualTo(typeof(List<Game>).Name));
        Assert.That(_vokab.Games.Count, Is.EqualTo(0));
        Assert.That(_vokab.GameIdCounter, Is.EqualTo(0));
        Assert.That(_vokab.PlayerIdCounter, Is.EqualTo(0));
    }

    [Test]
    public void VokabelnVersenkenAddGame()
    {
        _vokab.AddGame();
        
        Assert.That(_vokab.Games.Count, Is.EqualTo(1));
        Assert.That(_vokab.GameIdCounter, Is.EqualTo(1));
        
        Assert.That(_vokab.Games[0].Id, Is.EqualTo(0));
        Assert.That(_vokab.Games[0].Status, Is.EqualTo(0));
    }

    [Test]
    public void VokabelnVersenkenAddPlayer()
    {
        // Add Game
        _vokab.Games.Add(new Game(999));
        
        // Add first player
        Assert.That(_vokab.AddPlayer(999, "TestPlayerA"), Is.Not.Null);
        Assert.That(_vokab.Games[0].Status, Is.EqualTo(1));
        Assert.That(_vokab.Games[0].PlayerA.Id, Is.EqualTo(0));
        Assert.That(_vokab.Games[0].PlayerA.Name, Is.EqualTo("TestPlayerA"));
        
        // Add second player
        Assert.That(_vokab.AddPlayer(999, "TestPlayerB"), Is.Not.Null);
        Assert.That(_vokab.Games[0].Status, Is.EqualTo(3));
        Assert.That(_vokab.Games[0].PlayerB.Id, Is.EqualTo(1));
        Assert.That(_vokab.Games[0].PlayerB.Name, Is.EqualTo("TestPlayerB"));
        
        // Add third player to full game
        Assert.That(_vokab.AddPlayer(999, "TestPlayerC"), Is.Null);
        
        // Add player to nonexistent game
        Assert.That(_vokab.AddPlayer(888, "TestPlayerD"), Is.Null);
    }

    [Test]
    public void VokabelnVersenkenAddShip()
    {
        // Add Game
        _vokab.Games.Add(new Game(888));
        
        // Add first player
        Player? player = _vokab.AddPlayer(888, "TestPlayerA");
        
        // Place ship
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(0, 1, 1, 'v')), Is.EqualTo(1));
        
        // Place ship wrong game
        Assert.That(_vokab.AddShip(889, player.Id, new Ship(1, 3, 3, 'v')), Is.EqualTo(-1));
        
        // Place ship wrong player
        Assert.That(_vokab.AddShip(888, player.Id + 10, new Ship(1, 3, 3, 'v')), Is.EqualTo(-2));
        
        // Place ship invalid orientation
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(1, 3, 3, 'x')), Is.EqualTo(-3));
        
        // Place ship invalid type
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(100, 3, 3, 'v')), Is.EqualTo(-6));
        
        // Place Ship duplicated type
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(0, 3, 3, 'v')), Is.EqualTo(-7));
        
        // Place Ship overlapping
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(1, 1, 1, 'h')), Is.EqualTo(-8));
        
        // Place Ship out of bounds
        Assert.That(_vokab.AddShip(888, player.Id, new Ship(1, 10, 1, 'h')), Is.EqualTo(-4));
    }

    [Test]
    public void VokabelnVersenkenConfirmPlacement()
    {
        // Add Game
        _vokab.Games.Add(new Game(777));
        
        // Add first player
        Player? player = _vokab.AddPlayer(777, "TestPlayerA");
        
        // Place ships
        _vokab.AddShip(777, player.Id, new Ship(0, 1, 1, 'v'));
        _vokab.AddShip(777, player.Id, new Ship(1, 1, 6, 'v'));
        _vokab.AddShip(777, player.Id, new Ship(2, 4, 7, 'h'));
        
        // ConfirmPlacement Not all ships placed
        Assert.That(_vokab.ConfirmPlacement(777, player.Id), Is.EqualTo(-3));
        
        // Place remaining ships
        _vokab.AddShip(777, player.Id, new Ship(3, 5, 1, 'h'));
        _vokab.AddShip(777, player.Id, new Ship(4, 1, 4, 'h'));
        
        // ConfirmPlacement wrong game
        Assert.That(_vokab.ConfirmPlacement(776, player.Id), Is.EqualTo(-1));
        
        // ConfirmPlacement wrong player
        Assert.That(_vokab.ConfirmPlacement(777, player.Id + 10), Is.EqualTo(-2));
        
        // ConfirmPlacement
        Assert.That(_vokab.ConfirmPlacement(777, player.Id), Is.EqualTo(1));
    }
    
}

// The server must be running for these tests to work
[TestFixture]
public class ApiTest()
{
    private HttpClient _client;
    //private string _baseUrl =  "http://localhost:5148/";
    private string _baseUrl =  "http://localhost:8080/api/";

    [SetUp]
    public void Setup()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri(_baseUrl);
    }
    
    [Test]
    public async Task ApiGetError()
    {
        using HttpResponseMessage response = await _client.GetAsync("GetError");
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode());
        var responseString = await response.Content.ReadAsStringAsync();

        Assert.That(responseString, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_TEST","errorMessage":"This is a test error."}}"""));
    }

    [Test]
    public async Task ApiGamePlay()
    {
        // PlayGame
        using HttpResponseMessage response = await _client.GetAsync("PlayGame?name=TestPlayerA");
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode());
        var responseString = await response.Content.ReadAsStringAsync();
        
        Assert.That(responseString, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"status":"1"}}"""));
        
        // PlayGame 2nd Player
        using HttpResponseMessage response2 = await _client.GetAsync("PlayGame?name=TestPlayerB");
        Assert.DoesNotThrow(() => response2.EnsureSuccessStatusCode());
        var responseString2 = await response2.Content.ReadAsStringAsync();
        
        Assert.That(responseString2, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"status":"3"}}"""));
        
        // CreateGame
        using HttpResponseMessage response3 = await _client.GetAsync("CreateGame?name=TestPlayerC");
        Assert.DoesNotThrow(() => response3.EnsureSuccessStatusCode());
        var responseString3 = await response3.Content.ReadAsStringAsync();
        
        Assert.That(responseString3, Is.EqualTo("""{"status":"success","payload":{"user_id":2,"game_id":1,"status":"2"}}"""));
        
        // JoinGame
        using HttpResponseMessage response4 = await _client.GetAsync("JoinGame?gameId=1&name=TestPlayerD");
        Assert.DoesNotThrow(() => response4.EnsureSuccessStatusCode());
        var responseString4 = await response4.Content.ReadAsStringAsync();
        
        Assert.That(responseString4, Is.EqualTo("""{"status":"success","payload":{"user_id":3,"game_id":1,"status":"3"}}"""));
        
        // JoinGame Game does already exist
        using HttpResponseMessage response5 = await _client.GetAsync("JoinGame?gameId=1&name=TestPlayerE");
        Assert.DoesNotThrow(() => response5.EnsureSuccessStatusCode());
        var responseString5 = await response5.Content.ReadAsStringAsync();
        
        Assert.That(responseString5, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_FULL","errorMessage":"The game is full. No new players can join."}}"""));
        
        // GetPlayerName
        using HttpResponseMessage response6 = await _client.GetAsync("GetPlayerName?gameId=1&playerId=2");
        Assert.DoesNotThrow(() => response6.EnsureSuccessStatusCode());
        var responseString6 = await response6.Content.ReadAsStringAsync();
        
        Assert.That(responseString6, Is.EqualTo("""{"status":"success","payload":{"user_id":2,"game_id":1,"player_name":"TestPlayerC"}}"""));
        
        // GetGame
        using HttpResponseMessage response7 = await _client.GetAsync("GetGame?gameId=1");
        Assert.DoesNotThrow(() => response7.EnsureSuccessStatusCode());
        var responseString7 = await response7.Content.ReadAsStringAsync();
        
        Assert.That(responseString7, Is.EqualTo("""{"status":"success","payload":{"game_id":1,"status":3,"current_turn_player":-1,"winner":null,"playerA":{"id":2,"name":"TestPlayerC"},"playerB":{"id":3,"name":"TestPlayerD"}}}"""));

        using HttpResponseMessage response31 = await _client.GetAsync("GetGame?gameId=90");
        Assert.DoesNotThrow(() => response31.EnsureSuccessStatusCode());
        var responseString31 = await response31.Content.ReadAsStringAsync();

        Assert.That(responseString31, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The Provided game ID does not exist."}}"""));

        // Place Ship
        using HttpResponseMessage response8 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=0&x=1&y=1&orientation=v");
        Assert.DoesNotThrow(() => response8.EnsureSuccessStatusCode());
        var responseString8 = await response8.Content.ReadAsStringAsync();
        
        Assert.That(responseString8, Is.EqualTo("""{"status":"success","payload":{"game_id":0,"player_id":0,"ship":{"x":1,"y":1,"type":0,"orientation":"v","length":2}}}"""));
        
        // Place Ship duplicate type
        using HttpResponseMessage response9 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=0&x=3&y=3&orientation=v");
        Assert.DoesNotThrow(() => response9.EnsureSuccessStatusCode());
        var responseString9 = await response9.Content.ReadAsStringAsync();
        
        Assert.That(responseString9, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_TYPE_DUPLICATE","errorMessage":"A ship of the same type has already been placed."}}"""));

        // Place Ship game not found
        using HttpResponseMessage response32 = await _client.GetAsync("AddShip?gameId=99&playerId=0&type=1&x=1&y=6&orientation=v");
        Assert.DoesNotThrow(() => response32.EnsureSuccessStatusCode());
        var responseString32 = await response32.Content.ReadAsStringAsync();

        Assert.That(responseString32, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The provided game ID does not exist."}}"""));

        // Place Ship player not found
        using HttpResponseMessage response33 = await _client.GetAsync("AddShip?gameId=0&playerId=99&type=1&x=1&y=6&orientation=v");
        Assert.DoesNotThrow(() => response33.EnsureSuccessStatusCode());
        var responseString33 = await response33.Content.ReadAsStringAsync();

        Assert.That(responseString33, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_NOT_FOUND","errorMessage":"The specified player does not belong to the game."}}"""));

        // Place Ship type invalid
        using HttpResponseMessage response34 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=9&x=1&y=6&orientation=v");
        Assert.DoesNotThrow(() => response34.EnsureSuccessStatusCode());
        var responseString34 = await response34.Content.ReadAsStringAsync();

        Assert.That(responseString34, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_INVALID_TYPE","errorMessage":"The provided ship type is invalid."}}"""));

        // Place Ship invalid orientation
        using HttpResponseMessage response35 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=1&x=1&y=6&orientation=l");
        Assert.DoesNotThrow(() => response35.EnsureSuccessStatusCode());
        var responseString35 = await response35.Content.ReadAsStringAsync();

        Assert.That(responseString35, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_INVALID_ORIENTATION","errorMessage":"Orientation must be 'h' or 'v'."}}"""));

        // Place Ship overlapping
        using HttpResponseMessage response10 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=1&x=1&y=1&orientation=h");
        Assert.DoesNotThrow(() => response10.EnsureSuccessStatusCode());
        var responseString10 = await response10.Content.ReadAsStringAsync();
        
        Assert.That(responseString10, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_COLLISION","errorMessage":"Ship would overlap or touch an existing ship."}}"""));
        
        // Place Ship out of bounds
        using HttpResponseMessage response11 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=1&x=10&y=1&orientation=h");
        Assert.DoesNotThrow(() => response11.EnsureSuccessStatusCode());
        var responseString11 = await response11.Content.ReadAsStringAsync();

        Assert.That(responseString11, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_OUT_OF_BOUNDS","errorMessage":"Ship would be out of board bounds."}}"""));

        // Place remaining ships for Player1
        using HttpResponseMessage response12 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=1&x=1&y=6&orientation=v");
        using HttpResponseMessage response13 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=2&x=4&y=7&orientation=h");
        using HttpResponseMessage response14 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=3&x=5&y=1&orientation=h");
        using HttpResponseMessage response15 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=4&x=1&y=4&orientation=h");
        
        // ConfirmPlacement
        using HttpResponseMessage response16 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response16.EnsureSuccessStatusCode());
        var responseString16 = await response16.Content.ReadAsStringAsync();
        
        Assert.That(responseString16, Is.EqualTo("""{"status":"success","payload":{"game_id":0,"player_id":0,"game_status":3,"current_turn_player":-1}}"""));

        // Place Ship player ready
        using HttpResponseMessage response36 = await _client.GetAsync("AddShip?gameId=0&playerId=0&type=0&x=3&y=3&orientation=v");
        Assert.DoesNotThrow(() => response36.EnsureSuccessStatusCode());
        var responseString36 = await response36.Content.ReadAsStringAsync();

        Assert.That(responseString36, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_READY","errorMessage":"Player has already confirmed placement."}}"""));

        // Place Ships for Player2
        using HttpResponseMessage response17 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=0&x=0&y=0&orientation=h");
        using HttpResponseMessage response18 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=1&x=0&y=2&orientation=h");
        using HttpResponseMessage response19 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=2&x=0&y=4&orientation=h");
        
        // ConfirmPlacement Not all ships placed
        using HttpResponseMessage response20 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=1");
        Assert.DoesNotThrow(() => response20.EnsureSuccessStatusCode());
        var responseString20 = await response20.Content.ReadAsStringAsync();
        
        Assert.That(responseString20, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_NOT_ENOUGH_SHIPS","errorMessage":"Not all required ships have been placed."}}"""));

        // Shoot before confirming placement
        using HttpResponseMessage response47 = await _client.GetAsync("Shoot?gameId=0&playerId=1&x=0&y=0");
        Assert.DoesNotThrow(() => response47.EnsureSuccessStatusCode());
        var responseString47 = await response47.Content.ReadAsStringAsync();

        Assert.That(responseString47, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_SHOOT","errorMessage":"Not player's turn"}}"""));

        // GetVocabularyQuestion Game not running
        using HttpResponseMessage response89 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response89.EnsureSuccessStatusCode());
        var responseString89 = await response89.Content.ReadAsStringAsync();

        Assert.That(responseString89.Contains("ERROR_NOT_PLAYER_TURN"));

        // Place remaining ships for Player2 and confirm placement
        using HttpResponseMessage response21 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=3&x=0&y=6&orientation=h");
        using HttpResponseMessage response22 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=4&x=0&y=8&orientation=h");
        using HttpResponseMessage response23 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=1");

        // ConfirmPlacement Game not found
        using HttpResponseMessage response37 = await _client.GetAsync("ConfirmPlacement?gameId=99&playerId=0");
        Assert.DoesNotThrow(() => response37.EnsureSuccessStatusCode());
        var responseString37 = await response37.Content.ReadAsStringAsync();

        Assert.That(responseString37, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The provided game ID does not exist."}}"""));

        // ConfirmPlacement Player not found
        using HttpResponseMessage response38 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=99");
        Assert.DoesNotThrow(() => response38.EnsureSuccessStatusCode());
        var responseString38 = await response38.Content.ReadAsStringAsync();

        Assert.That(responseString38, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_NOT_FOUND","errorMessage":"The specified player does not belong to this game."}}"""));

        // GetTurn
        using HttpResponseMessage response39 = await _client.GetAsync("GetTurn?gameId=0");
        Assert.DoesNotThrow(() => response39.EnsureSuccessStatusCode());
        var responseString39 = await response39.Content.ReadAsStringAsync();

        Assert.That(responseString39, Is.EqualTo("""{"status":"success","payload":{"current_turn":0,"status":3,"winner":null}}"""));

        // GetTurn Game not found
        using HttpResponseMessage response40 = await _client.GetAsync("GetTurn?gameId=99");
        Assert.DoesNotThrow(() => response40.EnsureSuccessStatusCode());
        var responseString40 = await response40.Content.ReadAsStringAsync();

        Assert.That(responseString40, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The provided game ID does not exist."}}"""));

        // GetVocabularyQuestion Game not found
        using HttpResponseMessage response41 = await _client.GetAsync("GetVocabularyQuestion?gameId=99&playerId=0");
        Assert.DoesNotThrow(() => response41.EnsureSuccessStatusCode());
        var responseString41 = await response41.Content.ReadAsStringAsync();

        Assert.That(responseString41.Contains("ERROR_GAME_NOT_FOUND"));

        // GetVocabularyQuestion Player not found
        using HttpResponseMessage response42 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=99");
        Assert.DoesNotThrow(() => response42.EnsureSuccessStatusCode());
        var responseString42 = await response42.Content.ReadAsStringAsync();

        Assert.That(responseString42.Contains("ERROR_PLAYER_NOT_FOUND"));

        // GetVocabularyQuestion Not player turn
        using HttpResponseMessage response43 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=1");
        Assert.DoesNotThrow(() => response43.EnsureSuccessStatusCode());
        var responseString43 = await response43.Content.ReadAsStringAsync();

        Assert.That(responseString43.Contains("ERROR_NOT_PLAYER_TURN"));

        // GetVocabularyQuestion
        using HttpResponseMessage response24 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response24.EnsureSuccessStatusCode());
        var responseString24 = await response24.Content.ReadAsStringAsync();
        
        Assert.That(responseString24, Does.Contain("""{"status":"success","payload":{"user_id":0,"game_id":0,"question":"""));

        // Shoot into water
        using HttpResponseMessage response25 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=2&y=0");
        Assert.DoesNotThrow(() => response25.EnsureSuccessStatusCode());
        var responseString25 = await response25.Content.ReadAsStringAsync();
        
        Assert.That(responseString25, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"turn":1,"board":[0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));

        // GetEnemyShots Game not found
        using HttpResponseMessage response44 = await _client.GetAsync("GetEnemyShots?gameId=99&playerId=1&turn=0");
        Assert.DoesNotThrow(() => response44.EnsureSuccessStatusCode());
        var responseString44 = await response44.Content.ReadAsStringAsync();

        Assert.That(responseString44.Contains("ERROR_GAME_NOT_FOUND"));

        // GetEnemyShots Player not found
        using HttpResponseMessage response45 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=99&turn=0");
        Assert.DoesNotThrow(() => response45.EnsureSuccessStatusCode());
        var responseString45 = await response45.Content.ReadAsStringAsync();

        Assert.That(responseString45.Contains("ERROR_PLAYER_NOT_FOUND"));

        // GetEnemyShots
        using HttpResponseMessage response26 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=1&turn=0");
        Assert.DoesNotThrow(() => response26.EnsureSuccessStatusCode());
        var responseString26 = await response26.Content.ReadAsStringAsync();
        
        Assert.That(responseString26, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"enemy_shots":[0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // Shoot at ship
        using HttpResponseMessage response27 = await _client.GetAsync("Shoot?gameId=0&playerId=1&x=1&y=1");
        Assert.DoesNotThrow(() => response27.EnsureSuccessStatusCode());
        var responseString27 = await response27.Content.ReadAsStringAsync();
        
        Assert.That(responseString27, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"turn":1,"board":[0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // GetEnemyShots
        using HttpResponseMessage response28 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=0&turn=0");
        Assert.DoesNotThrow(() => response28.EnsureSuccessStatusCode());
        var responseString28 = await response28.Content.ReadAsStringAsync();
        
        Assert.That(responseString28, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"enemy_shots":[0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // Player1 Shoot at ship
        using HttpResponseMessage response29 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=0");
        
        // Player2 sink ship
        // Shoot at ship
        using HttpResponseMessage response30 = await _client.GetAsync("Shoot?gameId=0&playerId=1&x=1&y=2");
        Assert.DoesNotThrow(() => response30.EnsureSuccessStatusCode());
        var responseString30 = await response30.Content.ReadAsStringAsync();
        
        Assert.That(responseString30, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"turn":2,"board":[0,0,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // GetEnemyShots with sunken ship
        using HttpResponseMessage response46 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=0&turn=0");
        Assert.DoesNotThrow(() => response46.EnsureSuccessStatusCode());
        var responseString46 = await response46.Content.ReadAsStringAsync();
        
        Assert.That(responseString46, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"enemy_shots":[0,0,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));

        // Shoot Not player's turn
        using HttpResponseMessage response87 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=0");
        Assert.DoesNotThrow(() => response87.EnsureSuccessStatusCode());
        var responseString87 = await response87.Content.ReadAsStringAsync();

        Assert.That(responseString87, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_SHOOT","errorMessage":"Invalid coordinates or already shot"}}"""));

        // Shoot Game not found
        using HttpResponseMessage response48 = await _client.GetAsync("Shoot?gameId=99&playerId=0&x=0&y=0");
        Assert.DoesNotThrow(() => response48.EnsureSuccessStatusCode());
        var responseString48 = await response48.Content.ReadAsStringAsync();

        Assert.That(responseString48, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The Provided game ID does not exist."}}"""));

        // Shoot Player not found
        using HttpResponseMessage response49 = await _client.GetAsync("Shoot?gameId=0&playerId=99&x=0&y=0");
        Assert.DoesNotThrow(() => response49.EnsureSuccessStatusCode());
        var responseString49 = await response49.Content.ReadAsStringAsync();

        Assert.That(responseString49, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_NOT_FOUND","errorMessage":"The Provided player ID does not exist for this game."}}"""));

        // Shoot învalid coordinates
        using HttpResponseMessage response50 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=99&y=0");
        Assert.DoesNotThrow(() => response50.EnsureSuccessStatusCode());
        var responseString50 = await response50.Content.ReadAsStringAsync();

        Assert.That(responseString50, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_SHOOT","errorMessage":"Invalid coordinates or already shot"}}"""));

        // Shoot already shot coordinates
        using HttpResponseMessage response51 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=0");
        Assert.DoesNotThrow(() => response51.EnsureSuccessStatusCode());
        var responseString51 = await response51.Content.ReadAsStringAsync();

        Assert.That(responseString51, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_SHOOT","errorMessage":"Invalid coordinates or already shot"}}"""));

        // Shoot
        using HttpResponseMessage response52 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=1&y=0");

        // End Turn game not found
        using HttpResponseMessage response53 = await _client.GetAsync("EndTurn?gameId=99&playerId=1");
        Assert.DoesNotThrow(() => response53.EnsureSuccessStatusCode());
        var responseString53 = await response53.Content.ReadAsStringAsync();

        Assert.That(responseString53, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The provided game ID does not exist."}}"""));

        // End Turn player not found
        using HttpResponseMessage response54 = await _client.GetAsync("EndTurn?gameId=0&playerId=99");
        Assert.DoesNotThrow(() => response54.EnsureSuccessStatusCode());
        var responseString54 = await response54.Content.ReadAsStringAsync();

        Assert.That(responseString54, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_END_TURN","errorMessage":"Player not found"}}"""));

        // End Turn not player's turn
        using HttpResponseMessage response55 = await _client.GetAsync("EndTurn?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response55.EnsureSuccessStatusCode());
        var responseString55 = await response55.Content.ReadAsStringAsync();

        Assert.That(responseString55, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_END_TURN","errorMessage":"Not player's turn"}}"""));

        // End Turn
        using HttpResponseMessage response56 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");
        Assert.DoesNotThrow(() => response56.EnsureSuccessStatusCode());
        var responseString56 = await response56.Content.ReadAsStringAsync();

        Assert.That(responseString56, Is.EqualTo("""{"status":"success","payload":{"game_id":0,"current_turn_player":0}}"""));

        // Finish Game
        using HttpResponseMessage response57 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=2");
        using HttpResponseMessage response58 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response59 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=1&y=2");
        using HttpResponseMessage response60 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response61 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=2&y=2");
        using HttpResponseMessage response62 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response63 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=4");
        using HttpResponseMessage response64 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response65 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=1&y=4");
        using HttpResponseMessage response66 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response67 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=2&y=4");
        using HttpResponseMessage response68 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response69 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=6");
        using HttpResponseMessage response70 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response71 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=1&y=6");
        using HttpResponseMessage response72 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response73 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=2&y=6");
        using HttpResponseMessage response74 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response75 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=3&y=6");
        using HttpResponseMessage response76 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response77 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=0&y=8");
        using HttpResponseMessage response78 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response79 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=1&y=8");
        using HttpResponseMessage response80 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response81 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=2&y=8");
        using HttpResponseMessage response82 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        using HttpResponseMessage response83 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=3&y=8");
        using HttpResponseMessage response84 = await _client.GetAsync("EndTurn?gameId=0&playerId=1");

        // GetGameResult game not finished
        using HttpResponseMessage response97 = await _client.GetAsync("GetGameResult?gameId=0&playerId=0&name=TestPlayerA");
        Assert.DoesNotThrow(() => response97.EnsureSuccessStatusCode());
        var responseString97 = await response97.Content.ReadAsStringAsync();

        Assert.That(responseString97, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FINISHED","errorMessage":"The game is not finished yet."}}"""));

        // Shoot finish game
        using HttpResponseMessage response85 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=4&y=8");
        Assert.DoesNotThrow(() => response85.EnsureSuccessStatusCode());
        var responseString85 = await response85.Content.ReadAsStringAsync();

        Assert.That(responseString85, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"turn":18,"board":[3,3,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,4,4,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,5,5,5,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,6,6,6,6,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7,7,7,7,7,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],"game_finished":true,"winner":0}}"""));

        // Shoot after game finished
        using HttpResponseMessage response86 = await _client.GetAsync("Shoot?gameId=0&playerId=1&x=4&y=9");
        Assert.DoesNotThrow(() => response86.EnsureSuccessStatusCode());
        var responseString86 = await response86.Content.ReadAsStringAsync();

        Assert.That(responseString86, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_FINISHED","errorMessage":"The game is already finished."}}"""));

        // Shoot after game finished
        using HttpResponseMessage response88 = await _client.GetAsync("Shoot?gameId=0&playerId=0&x=4&y=9");
        Assert.DoesNotThrow(() => response88.EnsureSuccessStatusCode());
        var responseString88 = await response88.Content.ReadAsStringAsync();

        Assert.That(responseString88, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_FINISHED","errorMessage":"The game is already finished."}}"""));

        // GetVocabularyQuestion after Game finished
        using HttpResponseMessage response90 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response90.EnsureSuccessStatusCode());
        var responseString90 = await response90.Content.ReadAsStringAsync();

        Assert.That(responseString90, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_FINISHED","errorMessage":"The game is already finished."}}"""));

        // GetPlayerName
        using HttpResponseMessage response91 = await _client.GetAsync("GetPlayerName?gameId=0&playerId=0");
        Assert.DoesNotThrow(() => response91.EnsureSuccessStatusCode());
        var responseString91 = await response91.Content.ReadAsStringAsync();

        Assert.That(responseString91, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"player_name":"TestPlayerA"}}"""));

        // GetPlayerName game not found
        using HttpResponseMessage response92 = await _client.GetAsync("GetPlayerName?gameId=99&playerId=0");
        Assert.DoesNotThrow(() => response92.EnsureSuccessStatusCode());
        var responseString92 = await response92.Content.ReadAsStringAsync();

        Assert.That(responseString92, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The Provided game ID does not exist."}}"""));

        // GetPlayerName player not found
        using HttpResponseMessage response93 = await _client.GetAsync("GetPlayerName?gameId=0&playerId=99");
        Assert.DoesNotThrow(() => response93.EnsureSuccessStatusCode());
        var responseString93 = await response93.Content.ReadAsStringAsync();

        Assert.That(responseString93, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_NOT_FOUND","errorMessage":"The Provided player ID does not exist for this game."}}"""));

        // GetGameResult
        using HttpResponseMessage response94 = await _client.GetAsync("GetGameResult?gameId=0&playerId=0&name=TestPlayerA");
        Assert.DoesNotThrow(() => response94.EnsureSuccessStatusCode());
        var responseString94 = await response94.Content.ReadAsStringAsync();

        Assert.That(responseString94.Contains("success"));

        // GetGameResult game not found
        using HttpResponseMessage response95 = await _client.GetAsync("GetGameResult?gameId=99&playerId=0&name=TestPlayerA");
        Assert.DoesNotThrow(() => response95.EnsureSuccessStatusCode());
        var responseString95 = await response95.Content.ReadAsStringAsync();

        Assert.That(responseString95, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_NOT_FOUND","errorMessage":"The provided game ID does not exist."}}"""));

        // GetGameResult player not found
        using HttpResponseMessage response96 = await _client.GetAsync("GetGameResult?gameId=0&playerId=99&name=TestPlayerA");
        Assert.DoesNotThrow(() => response96.EnsureSuccessStatusCode());
        var responseString96 = await response96.Content.ReadAsStringAsync();

        Assert.That(responseString96, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_PLAYER_NOT_FOUND","errorMessage":"The provided player ID does not exist for this game."}}"""));

        // GetGameResult game result not found
        using HttpResponseMessage response98 = await _client.GetAsync("GetGameResult?gameId=0&playerId=0&name=TestNotAPlayer");
        Assert.DoesNotThrow(() => response98.EnsureSuccessStatusCode());
        var responseString98 = await response98.Content.ReadAsStringAsync();

        Assert.That(responseString98, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_GAME_RESULT_NOT_FOUND","errorMessage":"No game result found for this player."}}"""));

        // GetScoreboardEntry
        using HttpResponseMessage response99 = await _client.GetAsync("GetScoreboardEntry?name=TestPlayerA");
        Assert.DoesNotThrow(() => response99.EnsureSuccessStatusCode());
        var responseString99 = await response99.Content.ReadAsStringAsync();

        Assert.That(responseString99.Contains("success"));

        // GetScoreboardEntry entry not found
        using HttpResponseMessage response100 = await _client.GetAsync("GetScoreboardEntry?name=TestNotAPlayer");
        Assert.DoesNotThrow(() => response100.EnsureSuccessStatusCode());
        var responseString100 = await response100.Content.ReadAsStringAsync();

        Assert.That(responseString100, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_SCOREBOARD_NOT_FOUND","errorMessage":"No scoreboard entry found for this player."}}"""));
    }

    [Test]
    public async Task ApiGetTurn_GameNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("GetTurn?gameId=999999");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_GAME_NOT_FOUND"));
    }

    [Test]
    public async Task ApiGetScoreboardEntry_NotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("GetScoreboardEntry?name=NoSuchPlayer");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_SCOREBOARD_NOT_FOUND"));
    }

    [Test]
    public async Task ApiGetVocabularyQuestion_GameNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("GetVocabularyQuestion?gameId=999999&playerId=0");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_GAME_NOT_FOUND"));
    }

    [Test]
    public async Task ApiAddShip_GameNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("AddShip?gameId=999999&playerId=0&type=0&x=0&y=0&orientation=h");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_GAME_NOT_FOUND"));
    }

    [Test]
    public async Task ApiEndTurn_GameNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("EndTurn?gameId=999999&playerId=0");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_GAME_NOT_FOUND"));
    }

    [Test]
    public async Task ApiShoot_GameNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("Shoot?gameId=999999&playerId=0&turn=0&x=0&y=0");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.That(json.Contains("ERROR_GAME_NOT_FOUND"));
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
    }
    
}