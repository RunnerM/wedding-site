using Microsoft.EntityFrameworkCore;

namespace WeddingApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<GuestGroup> GuestGroups => Set<GuestGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GuestGroup>()
            .HasMany(g => g.Guests)
            .WithOne(g => g.GuestGroup)
            .HasForeignKey(g => g.GuestGroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

