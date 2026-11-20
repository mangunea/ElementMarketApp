using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ElementMarketApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Element> Elements => Set<Element>();
        public DbSet<Listing> Listings => Set<Listing>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Element>().HasKey(e => e.AtomicNum);
            mb.Entity<Listing>()
                .HasOne(l => l.Element)
                .WithMany(e => e.Listings)
                .HasForeignKey(l => l.ElementId);
        }

    }
}
