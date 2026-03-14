using Microsoft.EntityFrameworkCore;
using BowlingAPI.Models;

namespace BowlingAPI;

public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options) { }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bowler>(e =>
        {
            e.ToTable("Bowlers");
            e.HasKey(b => b.BowlerID);
            e.HasOne(b => b.Team)
                .WithMany()
                .HasForeignKey(b => b.TeamID);
        });
        modelBuilder.Entity<Team>(e =>
        {
            e.ToTable("Teams");
            e.HasKey(t => t.TeamID);
        });
    }
}
