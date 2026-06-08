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
}