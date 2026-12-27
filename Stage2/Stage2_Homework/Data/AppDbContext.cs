using Microsoft.EntityFrameworkCore;
using Stage2_Homework.Entities;

namespace Stage2_Homework.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Show> Shows => Set<Show>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLog> OrderLogs => Set<OrderLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(o =>
        {
            o.HasIndex(o => new { o.ShowId, o.BuyerEmail }).IsUnique();
            o.HasIndex(o => new { o.BuyerEmail, o.CreatedAt });

            o.HasOne(o => o.Show)
             .WithMany()
             .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<OrderLog>(o =>
        {
            o.HasOne(o => o.Order)
             .WithMany()
             .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Show>(s =>
        {
            s.Property(s => s.TicketPrice).HasPrecision(10, 2);

            s.HasOne(s => s.Venue)
             .WithMany(ve => ve.Shows)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
