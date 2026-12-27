using Microsoft.EntityFrameworkCore;
using Stage2_Lesson.Entities;

namespace Stage2_Lesson.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<TicketZone> TicketZones => Set<TicketZone>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.HasIndex(o => new { o.BuyerEmail, o.CreatedAt });   // 複合索引：查某人的訂單、依時間排序

            e.HasOne(o => o.TicketZone)
             .WithMany()
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketZone>(e =>
        {
            e.Property(z => z.Price).HasPrecision(10, 2);

            e.HasOne(z => z.Event)
             .WithMany(ev => ev.TicketZones)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}