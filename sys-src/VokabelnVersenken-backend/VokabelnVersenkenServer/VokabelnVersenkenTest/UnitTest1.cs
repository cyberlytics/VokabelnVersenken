namespace VokabelnVersenkenTest;

using VokabelnVersenkenServer;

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