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
}

// The server must be running for these tests to work
[TestFixture]
public class ApiTest()
{
    private HttpClient _client;
    private string _baseUrl =  "http://localhost:5148/";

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

        response.EnsureSuccessStatusCode();
        
        var responseString = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"{responseString}\n");
        Assert.That(responseString, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_TEST","errorMessage":"This is a test error."}}"""));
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