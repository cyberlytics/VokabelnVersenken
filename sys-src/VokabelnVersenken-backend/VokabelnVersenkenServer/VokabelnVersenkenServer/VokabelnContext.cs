using Microsoft.EntityFrameworkCore;

namespace VokabelnVersenkenServer;

public class VokabelnContext : DbContext
{
    public VokabelnContext(
        DbContextOptions<VokabelnContext> options)
        : base(options)
    {
    }

    public DbSet<Vocabulary> Vocabulary { get; set; }

    public DbSet<ScoreboardEntry> ScoreboardEntries { get; set; }

    public DbSet<GameResult> GameResults { get; set; }
}