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
        
        Assert.That(responseString7, Is.EqualTo("""{"status":"success","payload":{"game_id":1,"status":3,"playerA":{"id":2,"name":"TestPlayerC"},"playerB":{"id":3,"name":"TestPlayerD"}}}"""));
        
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
        
        Assert.That(responseString16, Is.EqualTo("""{"status":"success","payload":{"game_id":0,"player_id":0,"game_status":3}}"""));
        
        // Place Ships for Player2
        using HttpResponseMessage response17 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=0&x=1&y=1&orientation=v");
        using HttpResponseMessage response18 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=1&x=1&y=6&orientation=v");
        using HttpResponseMessage response19 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=2&x=4&y=7&orientation=h");
        
        // ConfirmPlacement Not all ships placed
        using HttpResponseMessage response20 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=1");
        Assert.DoesNotThrow(() => response20.EnsureSuccessStatusCode());
        var responseString20 = await response20.Content.ReadAsStringAsync();
        
        Assert.That(responseString20, Is.EqualTo("""{"status":"error","payload":{"errorCode":"ERROR_NOT_ENOUGH_SHIPS","errorMessage":"Not all required ships have been placed."}}"""));
        
        // Place remaining ships for Player2 and confirm placement
        using HttpResponseMessage response21 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=3&x=5&y=1&orientation=h");
        using HttpResponseMessage response22 = await _client.GetAsync("AddShip?gameId=0&playerId=1&type=4&x=1&y=4&orientation=h");
        using HttpResponseMessage response23 = await _client.GetAsync("ConfirmPlacement?gameId=0&playerId=1");
        
//        // GetVocabularyQuestion
//        using HttpResponseMessage response24 = await _client.GetAsync("GetVocabularyQuestion?gameId=0&playerId=1");
//        Assert.DoesNotThrow(() => response24.EnsureSuccessStatusCode());
//        var responseString24 = await response24.Content.ReadAsStringAsync();
//        
//        Assert.That(responseString24, Is.EqualTo(""""""));
        
        // Shoot into water
        using HttpResponseMessage response25 = await _client.GetAsync("Shoot?gameId=0&playerId=0&turn=0&x=0&y=0");
        Assert.DoesNotThrow(() => response25.EnsureSuccessStatusCode());
        var responseString25 = await response25.Content.ReadAsStringAsync();
        
        Assert.That(responseString25, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"turn":0,"board":[1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // GetEnemyShots
        using HttpResponseMessage response26 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=1&turn=0");
        Assert.DoesNotThrow(() => response26.EnsureSuccessStatusCode());
        var responseString26 = await response26.Content.ReadAsStringAsync();
        
        Assert.That(responseString26, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"enemy_shots":[1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // Shoot at ship
        using HttpResponseMessage response27 = await _client.GetAsync("Shoot?gameId=0&playerId=1&turn=0&x=1&y=1");
        Assert.DoesNotThrow(() => response27.EnsureSuccessStatusCode());
        var responseString27 = await response27.Content.ReadAsStringAsync();
        
        Assert.That(responseString27, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"turn":0,"board":[0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // GetEnemyShots
        using HttpResponseMessage response28 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=0&turn=0");
        Assert.DoesNotThrow(() => response28.EnsureSuccessStatusCode());
        var responseString28 = await response28.Content.ReadAsStringAsync();
        
        Assert.That(responseString28, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"enemy_shots":[0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // Player1 Shoot at ship
        using HttpResponseMessage response29 = await _client.GetAsync("Shoot?gameId=0&playerId=0&turn=0&x=1&y=1");
        
        // Player2 sink ship
        // Shoot at ship
        using HttpResponseMessage response30 = await _client.GetAsync("Shoot?gameId=0&playerId=1&turn=0&x=1&y=2");
        Assert.DoesNotThrow(() => response30.EnsureSuccessStatusCode());
        var responseString30 = await response30.Content.ReadAsStringAsync();
        
        Assert.That(responseString30, Is.EqualTo("""{"status":"success","payload":{"user_id":1,"game_id":0,"turn":0,"board":[0,0,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
        
        // GetEnemyShots with sunken ship
        using HttpResponseMessage response31 = await _client.GetAsync("GetEnemyShots?gameId=0&playerId=0&turn=0");
        Assert.DoesNotThrow(() => response31.EnsureSuccessStatusCode());
        var responseString31 = await response31.Content.ReadAsStringAsync();
        
        Assert.That(responseString31, Is.EqualTo("""{"status":"success","payload":{"user_id":0,"game_id":0,"enemy_shots":[0,0,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}}"""));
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