/*
 Author: Maxime Aubin
Purpose: the database context, which maps the models and the identity tables to the database
*/

using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Data
{
    /// <summary>database context holding the identity tables plus the marketplace tables</summary>
    /// <param name="options">provider and connection options supplied by dependency injection</param>
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User>(options)
    {
        /// <summary>all the elements that can be sold</summary>
        public DbSet<Element> Elements => Set<Element>();
        /// <summary>all the listings, active and sold out</summary>
        public DbSet<Listing> Listings => Set<Listing>();
        /// <summary>all the purchases that have been made</summary>
        public DbSet<Purchase> Purchases => Set<Purchase>();
        /// <summary>all the chat messages</summary>
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        /// <summary>configures the keys and relationships of the model</summary>
        /// <param name="mb">the builder used to describe the model</param>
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
