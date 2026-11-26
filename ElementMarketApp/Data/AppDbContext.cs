/*
 Author: Maxime Aubin
Purpose: 
 */

using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Element> Elements => Set<Element>();
        public DbSet<Listing> Listings => Set<Listing>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<IdentityPasskeyData>().HasNoKey();
            base.OnModelCreating(mb);
            mb.Entity<Element>().HasKey(e => e.AtomicNum);
            mb.Entity<Listing>()
                .HasOne(l => l.Element)
                .WithMany(e => e.Listings)
                .HasForeignKey(l => l.ElementId);
        }

    }
}
