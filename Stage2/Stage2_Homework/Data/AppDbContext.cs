using Microsoft.EntityFrameworkCore;
using Stage2_Homework.Entities;

namespace Stage2_Homework.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Show> Shows => Set<Show>();
    public DbSet<Venue> Venues => Set<Venue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Show>(s =>
        {
            s.Property(s => s.TicketPrice).HasPrecision(10, 2);

            s.HasOne(s => s.Venue)
             .WithMany(ve => ve.Shows)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
