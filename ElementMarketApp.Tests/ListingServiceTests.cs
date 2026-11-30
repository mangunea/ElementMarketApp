using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ElementMarketApp.Tests
{
    [TestFixture]
    public class ListingServiceTests
    {
        private Data.AppDbContext _context = null!;
        private ListingService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _service = new ListingService(_context, new PriceRangePolicy());
        }

        [TearDown]
        public void TearDown() => _context.Dispose();

        [Test]
        public async Task CreateListing_QuantityTooSmall_Fails()
        {
            var result = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 0);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Does.Contain("Quantity"));
        }

        [Test]
        public async Task CreateListing_QuantityAboveMax_Fails()
        {
            var result = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, ListingService.MaxQuantity + 1);

            Assert.That(result.Succeeded, Is.False);
        }

        [Test]
        public async Task CreateListing_ElementDoesNotExist_Fails()
        {
            var result = await _service.CreateListingAsync("seller1", 999, 2.00m, 10);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Does.Contain("element"));
        }

        [Test]
        public async Task CreateListing_PriceOutsideRange_Fails()
        {
            var result = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 999.00m, 10);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Does.Contain("between"));
        }

        [Test]
        public async Task CreateListing_ValidInput_SavesListingAndRoundsPrice()
        {
            var result = await _service.CreateListingAsync("seller1", TestDb.Oxygen.AtomicNum, 3.456m, 50);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Value!.PricePerUnit, Is.EqualTo(3.46m));
            Assert.That(result.Value.AvailableQuantity, Is.EqualTo(50));
            Assert.That(result.Value.IsActive, Is.True);
            Assert.That(await _context.Listings.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task CancelListing_ByOwner_HidesTheListing()
        {
            var created = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 5);
            int id = created.Value!.Id;

            var result = await _service.CancelListingAsync(id, "seller1");

            Assert.That(result.Succeeded, Is.True);
            Assert.That((await _context.Listings.FindAsync(id))!.IsActive, Is.False);
        }

        [Test]
        public async Task CancelListing_ByAnotherUser_Fails()
        {
            var created = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 5);

            var result = await _service.CancelListingAsync(created.Value!.Id, "someoneElse");

            Assert.That(result.Succeeded, Is.False);
            Assert.That((await _context.Listings.FindAsync(created.Value!.Id))!.IsActive, Is.True);
        }

        [Test]
        public async Task CancelListing_AlreadyCancelled_Fails()
        {
            var created = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 5);
            int id = created.Value!.Id;
            await _service.CancelListingAsync(id, "seller1");

            var result = await _service.CancelListingAsync(id, "seller1");

            Assert.That(result.Succeeded, Is.False);
        }

        [Test]
        public async Task GetActiveListingsForSeller_ReturnsOnlyOwnActiveListingsNewestFirst()
        {
            var first = await _service.CreateListingAsync("seller1", TestDb.Hydrogen.AtomicNum, 2.00m, 5);
            var second = await _service.CreateListingAsync("seller1", TestDb.Oxygen.AtomicNum, 4.00m, 5);
            await _service.CreateListingAsync("seller2", TestDb.Calcium.AtomicNum, 20.00m, 5);
            await _service.CancelListingAsync(first.Value!.Id, "seller1");

            List<Listing> listings = await _service.GetActiveListingsForSellerAsync("seller1");

            Assert.That(listings, Has.Count.EqualTo(1));
            Assert.That(listings[0].Id, Is.EqualTo(second.Value!.Id));
            Assert.That(listings[0].Element, Is.Not.Null);
        }
    }
}
