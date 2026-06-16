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