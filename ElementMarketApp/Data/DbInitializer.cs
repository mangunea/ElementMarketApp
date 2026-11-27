/*
Author: Alessandra Mangune
Purpose of code: applies migrations, adds to the element table, and seeds demo marketplace data
*/

using System.Globalization;
using System.Text.Json;
using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ElementMarketApp.Data
{
    public static class DbInitializer
    {
        private const int _lastKnownElement = 118;
        private static readonly string[] _numberNames = ["atomicNumber", "atomic_number", "number"];
        private static readonly string[] _symbolNames = ["symbol"];
        private static readonly string[] _nameNames = ["name"];
        private static readonly string[] _massNames = ["atomicMass", "atomic_mass", "mass", "atomicWeight", "atomic_weight"];

        //demo accounts so every page has content when signed in
        private const string _sellerEmail = "seller@demo.com";
        private const string _buyerEmail = "buyer@demo.com";
        private const string _demoPassword = "password123";

        //applies the migrations and seeds the element table plus demo marketplace data
        public static void Initialize(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
            SeedElements(context);
            SeedDemoDataAsync(services).GetAwaiter().GetResult();
        }

        //adds the periodic table when the element table is empty
        private static void SeedElements(AppDbContext context)
        {
            if (context.Elements.Any())
            {
                return;
            }

            List<Element> elements = LoadFromJson(Path.Combine(AppContext.BaseDirectory, "Data", "elements.json"));

            context.Elements.AddRange(elements.OrderBy(e => e.AtomicNum));
            context.SaveChanges();
        }

        //creates demo users, listings, purchases and chat messages so each view has content
        private static async Task SeedDemoDataAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            User seller = await userManager.FindByEmailAsync(_sellerEmail)
                ?? await CreateDemoUserAsync(userManager, _sellerEmail, "Demo Seller");
            User buyer = await userManager.FindByEmailAsync(_buyerEmail)
                ?? await CreateDemoUserAsync(userManager, _buyerEmail, "Demo Buyer");

            await SeedListingsAsync(context, seller, buyer);
            await SeedPurchasesAsync(context, seller, buyer);
            await SeedChatAsync(context, seller, buyer);
        }

        //creates a demo account with a known password
        private static async Task<User> CreateDemoUserAsync(UserManager<User> userManager, string email, string name)
        {
            var user = new User { UserName = email, Email = email, Name = name };
            var result = await userManager.CreateAsync(user, _demoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not create demo user {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
            }
            return user;
        }

        //one active listing per element so every element shows up in the market and formula searches
        private static async Task SeedListingsAsync(AppDbContext context, User seller, User buyer)
        {
            List<Element> elements = await context.Elements.OrderBy(e => e.AtomicNum).ToListAsync();
            DateTime now = DateTime.UtcNow;
            int added = 0;
            foreach (Element element in elements)
            {
                bool alreadyListed = await context.Listings
                    .AnyAsync(l => l.ElementId == element.AtomicNum && (l.SellerId == seller.Id || l.SellerId == buyer.Id));
                if (alreadyListed)
                {
                    continue;
                }

                User owner = element.AtomicNum % 2 == 0 ? seller : buyer;
                decimal price = Math.Round((element.MinPrice + element.MaxPrice) / 2m, 2);
                context.Listings.Add(new Listing
                {
                    SellerId = owner.Id,
                    ElementId = element.AtomicNum,
                    AvailableQuantity = 10 + element.AtomicNum % 40,
                    PricePerUnit = price,
                    ListingDate = now.AddDays(-(elements.Count - element.AtomicNum)),
                    IsActive = true
                });
                added++;
            }
            if (added > 0)
            {
                await context.SaveChangesAsync();
            }
        }

        //a few purchases so the buyer's purchase history page has content
        private static async Task SeedPurchasesAsync(AppDbContext context, User seller, User buyer)
        {
            if (await context.Purchases.AnyAsync(p => p.BuyerId == buyer.Id))
            {
                return;
            }

            int[] boughtElements = [2, 6, 8, 26]; // He, C, O, Fe
            DateTime now = DateTime.UtcNow;
            int i = 0;
            foreach (int atomicNum in boughtElements)
            {
                Listing? listing = await context.Listings
                    .FirstOrDefaultAsync(l => l.ElementId == atomicNum && l.SellerId == seller.Id && l.IsActive);
                if (listing == null)
                {
                    continue;
                }

                int quantity = 1 + atomicNum % 3;
                if (quantity >= listing.AvailableQuantity)
                {
                    quantity = 1;
                }
                context.Purchases.Add(new Purchase
                {
                    BuyerId = buyer.Id,
                    SellerId = listing.SellerId,
                    ElementId = listing.ElementId,
                    Quantity = quantity,
                    PricePerUnit = listing.PricePerUnit,
                    PurchaseDate = now.AddHours(-(boughtElements.Length - i++))
                });
                listing.Remove(quantity);
            }
            await context.SaveChangesAsync();
        }

        //a short conversation on a few of the seller's listings so the messages pages have content
        private static async Task SeedChatAsync(AppDbContext context, User seller, User buyer)
        {
            if (await context.ChatMessages.AnyAsync(m => m.BuyerId == buyer.Id || m.BuyerId == seller.Id))
            {
                return;
            }

            int[] chatElements = [2, 6, 8]; // He, C, O
            DateTime now = DateTime.UtcNow;
            foreach (int atomicNum in chatElements)
            {
                Listing? listing = await context.Listings
                    .Include(l => l.Element)
                    .FirstOrDefaultAsync(l => l.ElementId == atomicNum && l.SellerId == seller.Id && l.IsActive);
                if (listing == null)
                {
                    continue;
                }

                string symbol = listing.Element?.Symbol ?? "element";
                var ask = new ChatMessage
                {
                    ListingId = listing.Id,
                    BuyerId = buyer.Id,
                    Message = $"Hi! Is your {symbol} listing still available?",
                    SentAt = now.AddMinutes(-30)
                };
                context.ChatMessages.Add(ask);
                context.Entry(ask).Property("SenderId").CurrentValue = buyer.Id;
                var reply = new ChatMessage
                {
                    ListingId = listing.Id,
                    BuyerId = listing.SellerId,
                    Message = "Yes it is! How many units would you like?",
                    SentAt = now.AddMinutes(-25)
                };
                context.ChatMessages.Add(reply);
                context.Entry(reply).Property("SenderId").CurrentValue = listing.SellerId;
            }
            await context.SaveChangesAsync();
        }

        //reads the elements from the JSON file
        private static List<Element> LoadFromJson(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Element data file not found. Set 'Copy to Output Directory' on Data/elements.json.", path);
            }

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            var result = new List<Element>();

            foreach (JsonElement item in FindElementObjects(document.RootElement))
            {
                string? symbol = ReadString(item, _symbolNames);
                string? name = ReadString(item, _nameNames);
                decimal? number = ReadNumber(item, _numberNames);
                if (symbol == null || name == null || number == null || number > _lastKnownElement)
                {
                    continue; // skip rows missing the essentials or beyond element 118
                }

                result.Add(Build((int)number.Value, symbol, name, ReadNumber(item, _massNames) ?? 0m));
            }

            if (result.Count == 0)
            {
                throw new InvalidOperationException("No elements could be read from elements.json. Check the property names in DbInitializer.");
            }
            return result;
        }

        //finds the element objects
        private static IEnumerable<JsonElement> FindElementObjects(JsonElement root)
        {
            if (root.ValueKind == JsonValueKind.Array)
            {
                return root.EnumerateArray();
            }

            foreach (JsonProperty property in root.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    return property.Value.EnumerateArray();
                }
            }

            return root.EnumerateObject().Select(p => p.Value).Where(v => v.ValueKind == JsonValueKind.Object);
        }

        //finds the proprty ignoring case
        private static JsonElement? Find(JsonElement item, string[] names)
        {
            foreach (JsonProperty property in item.EnumerateObject())
            {
                if (names.Any(n => string.Equals(n, property.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    return property.Value;
                }
            }
            return null;
        }

        //reads text value
        private static string? ReadString(JsonElement item, string[] names)
        {
            JsonElement? value = Find(item, names);
            return value?.ValueKind == JsonValueKind.String ? value.Value.GetString() : null;
        }

        
        //reads a number that can be store as a text
        private static decimal? ReadNumber(JsonElement item, string[] names)
        {
            JsonElement? value = Find(item, names);
            if (value == null)
            {
                return null;
            }
            if (value.Value.ValueKind == JsonValueKind.Number)
            {
                return value.Value.GetDecimal();
            }
            if (value.Value.ValueKind == JsonValueKind.String)
            {
                string text = value.Value.GetString()!.Split('(', '[')[0].Trim();
                if (decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal parsed))
                {
                    return parsed;
                }
            }
            return null;
        }


        //makes an element with a price range of whole numbers
        private static Element Build(int atomicNumber, string symbol, string name, decimal mass)
        {
            // heavier elements cost more.
            decimal minPrice = Math.Ceiling(1m + atomicNumber * 0.5m);
            decimal maxPrice = minPrice * 25m;

            return new Element
            {
                AtomicNum = atomicNumber,
                Symbol = symbol,
                ElementName = name,
                Mass = Math.Round(mass, 4),
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };
        }
    }
}