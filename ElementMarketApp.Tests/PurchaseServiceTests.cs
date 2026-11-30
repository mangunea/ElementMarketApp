using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ElementMarketApp.Tests
{
    [TestFixture]
    public class PurchaseServiceTests
    {
        private Data.AppDbContext _context = null!;
        private ListingService _listingService = null!;
        private PurchaseService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _listingService = new ListingService(_context, new PriceRangePolicy());
            _service = new PurchaseService(_context);
        }

        [TearDown]
        public void TearDown() => _context.Dispose();

        private async Task<int> CreateListingAsync(string sellerId, int atomicNumber, decimal price, int quantity)
        {
            var result = await _listingService.CreateListingAsync(sellerId, atomicNumber, price, quantity);
            Assert.That(result.Succeeded, Is.True, result.Error);
            return result.Value!.Id;
        }

        [Test]
        public async Task Buy_ZeroQuantity_Fails()
        {
            int listingId = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 10);

            var result = await _service.BuyAsync("buyer1", listingId, 0);

            Assert.That(result.Succeeded, Is.False);
        }

        [Test]
        public async Task Buy_ListingDoesNotExist_Fails()
        {
            var result = await _service.BuyAsync("buyer1", 999, 1);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Does.Contain("no longer exists"));
        }

        [Test]
        public async Task Buy_MoreThanAvailable_FailsAndKeepsStock()
        {
            int listingId = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 3);

            var result = await _service.BuyAsync("buyer1", listingId, 4);

            Assert.That(result.Succeeded, Is.False);
            Assert.That((await _context.Listings.FindAsync(listingId))!.AvailableQuantity, Is.EqualTo(3));
            Assert.That(await _context.Purchases.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task Buy_ValidAmount_CreatesPurchaseAndReducesStock()
        {
            int listingId = await CreateListingAsync("seller1", TestDb.Oxygen.AtomicNum, 4.00m, 10);

            var result = await _service.BuyAsync("buyer1", listingId, 4);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Value!.Quantity, Is.EqualTo(4));
            Assert.That(result.Value.TotalPrice, Is.EqualTo(16.00m));
            Assert.That(result.Value.SellerId, Is.EqualTo("seller1"));
            Assert.That((await _context.Listings.FindAsync(listingId))!.AvailableQuantity, Is.EqualTo(6));
        }

        [Test]
        public async Task Buy_EntireStock_DeactivatesListing()
        {
            int listingId = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 5);

            var result = await _service.BuyAsync("buyer1", listingId, 5);

            Assert.That(result.Succeeded, Is.True);
            var listing = await _context.Listings.FindAsync(listingId);
            Assert.That(listing!.AvailableQuantity, Is.EqualTo(0));
            Assert.That(listing.IsActive, Is.False);
        }

        [Test]
        public async Task BuyMany_OneRequestInvalid_NothingIsBought()
        {
            int okListing = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 10);
            int smallListing = await CreateListingAsync("seller1", TestDb.Oxygen.AtomicNum, 4.00m, 2);

            var result = await _service.BuyManyAsync("buyer1", new[]
            {
                new PurchaseRequest(okListing, 1),
                new PurchaseRequest(smallListing, 5)
            });

            Assert.That(result.Succeeded, Is.False);
            Assert.That(await _context.Purchases.CountAsync(), Is.EqualTo(0));
            Assert.That((await _context.Listings.FindAsync(okListing))!.AvailableQuantity, Is.EqualTo(10));
        }

        [Test]
        public async Task BuyMany_SameListingTwice_QuantitiesAreAdded()
        {
            int listingId = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 10);

            var result = await _service.BuyManyAsync("buyer1", new[]
            {
                new PurchaseRequest(listingId, 3),
                new PurchaseRequest(listingId, 4)
            });

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Value, Has.Count.EqualTo(1));
            Assert.That(result.Value![0].Quantity, Is.EqualTo(7));
            Assert.That((await _context.Listings.FindAsync(listingId))!.AvailableQuantity, Is.EqualTo(3));
        }

        [Test]
        public async Task GetPurchasesForBuyer_ReturnsOnlyOwnPurchasesNewestFirst()
        {
            int listing = await CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 10);
            await _service.BuyAsync("buyer1", listing, 2);
            await _service.BuyAsync("buyer2", listing, 3);

            List<Purchase> purchases = await _service.GetPurchasesForBuyerAsync("buyer1");

            Assert.That(purchases, Has.Count.EqualTo(1));
            Assert.That(purchases[0].BuyerId, Is.EqualTo("buyer1"));
            Assert.That(purchases[0].Element, Is.Not.Null);
            Assert.That(purchases[0].Seller, Is.Not.Null);
            Assert.That(purchases[0].Seller!.Id, Is.EqualTo("seller1"));
        }
    }
}
