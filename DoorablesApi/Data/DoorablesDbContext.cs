using DoorablesItems;
using Microsoft.EntityFrameworkCore;

namespace DoorablesApi.Data;

public class DoorablesDbContext : DbContext
{
    public DoorablesDbContext(DbContextOptions<DoorablesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(item =>
        {
            item.HasKey(i => i.Id);
            item.OwnsMany(i => i.Owned, owned =>
            {
                owned.WithOwner().HasForeignKey("ItemId");
                owned.Property<int>("Id");
                owned.HasKey("Id");
            });
        });
    }
}
