using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ElementMarketApp.Tests
{
    /// <summary>
    /// creates an in-memory database for each test, seeded with a few elements and users,
    /// so the service tests do not touch the real sqlite database
    /// </summary>
    public static class TestDb
    {
        /// <summary>hydrogen, allowed price 1.00 to 5.00</summary>
        public static readonly Element Hydrogen = new() { AtomicNum = 1, Symbol = "H", ElementName = "Hydrogen", Mass = 1.008m, MinPrice = 1.00m, MaxPrice = 5.00m };

        /// <summary>oxygen, allowed price 2.00 to 10.00</summary>
        public static readonly Element Oxygen = new() { AtomicNum = 8, Symbol = "O", ElementName = "Oxygen", Mass = 15.999m, MinPrice = 2.00m, MaxPrice = 10.00m };

        /// <summary>calcium, allowed price 10.00 to 50.00</summary>
        public static readonly Element Calcium = new() { AtomicNum = 20, Symbol = "Ca", ElementName = "Calcium", Mass = 40.078m, MinPrice = 10.00m, MaxPrice = 50.00m };

        /// <summary>creates a fresh in-memory context seeded with the test elements and users, each call gets its own isolated database</summary>
        public static AppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString(), new InMemoryDatabaseRoot())
                .Options;

            var context = new AppDbContext(options);
            context.Elements.AddRange(
                new Element { AtomicNum = Hydrogen.AtomicNum, Symbol = Hydrogen.Symbol, ElementName = Hydrogen.ElementName, Mass = Hydrogen.Mass, MinPrice = Hydrogen.MinPrice, MaxPrice = Hydrogen.MaxPrice },
                new Element { AtomicNum = Oxygen.AtomicNum, Symbol = Oxygen.Symbol, ElementName = Oxygen.ElementName, Mass = Oxygen.Mass, MinPrice = Oxygen.MinPrice, MaxPrice = Oxygen.MaxPrice },
                new Element { AtomicNum = Calcium.AtomicNum, Symbol = Calcium.Symbol, ElementName = Calcium.ElementName, Mass = Calcium.Mass, MinPrice = Calcium.MinPrice, MaxPrice = Calcium.MaxPrice });
            context.Users.AddRange(
                new User { Id = "seller1", UserName = "seller1", Name = "Seller One" },
                new User { Id = "seller2", UserName = "seller2", Name = "Seller Two" },
                new User { Id = "buyer1", UserName = "buyer1", Name = "Buyer One" },
                new User { Id = "buyer2", UserName = "buyer2", Name = "Buyer Two" });
            context.SaveChanges();
            return context;
        }
    }
}
