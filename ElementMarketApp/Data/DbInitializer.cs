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
    /// <summary>sets up the database when the application starts: migrations, the elements from the JSON file, and demo data</summary>
    public static class DbInitializer
    {
        /// <summary>atomic number of the last element that has really been observed, anything higher is skipped</summary>
        private const int _lastKnownElement = 118;
        /// <summary>property names that can hold the atomic number in the JSON file</summary>
        private static readonly string[] _numberNames = ["atomicNumber", "atomic_number", "number"];
        /// <summary>property names that can hold the symbol in the JSON file</summary>
        private static readonly string[] _symbolNames = ["symbol"];
        /// <summary>property names that can hold the element name in the JSON file</summary>
        private static readonly string[] _nameNames = ["name"];
        /// <summary>property names that can hold the atomic mass in the JSON file</summary>
        private static readonly string[] _massNames = ["atomicMass", "atomic_mass", "mass", "atomicWeight", "atomic_weight"];

        //demo accounts so every page has content when signed in
        /// <summary>email of the demo seller account</summary>
        private const string _sellerEmail = "seller@demo.com";
        /// <summary>email of the demo buyer account</summary>
        private const string _buyerEmail = "buyer@demo.com";
        /// <summary>password of both demo accounts</summary>
        private const string _demoPassword = "password123";

        /// <summary>applies the migrations and seeds the element table plus demo marketplace data</summary>
        /// <param name="services">service provider used to get the database context and the user manager</param>
        public static void Initialize(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
            SeedElements(context);
            SeedDemoDataAsync(services).GetAwaiter().GetResult();
        }

        /// <summary>adds the periodic table when the element table is empty</summary>
        /// <param name="context">database context used to save the elements</param>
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

        /// <summary>creates demo users, listings, purchases and chat messages so each view has content</summary>
        /// <param name="services">service provider used to get the database context and the user manager</param>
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

        /// <summary>creates a demo account with a known password</summary>
        /// <param name="userManager">identity service used to create the user</param>
        /// <param name="email">email and user name of the new account</param>
        /// <param name="name">display name of the new account</param>
        /// <returns>the new user, an exception is thrown if the account could not be created</returns>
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

        /// <summary>one active listing per element so every element shows up in the market and formula searches</summary>
        /// <param name="context">database context used to read the elements and save the listings</param>
        /// <param name="seller">demo seller, owns the listings of the even numbered elements</param>
        /// <param name="buyer">demo buyer, owns the listings of the odd numbered elements</param>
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

        /// <summary>a few purchases so the buyer's purchase history page has content</summary>
        /// <param name="context">database context used to read the listings and save the purchases</param>
        /// <param name="seller">demo seller, the listings are bought from this user</param>
        /// <param name="buyer">demo buyer, makes the purchases</param>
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

        /// <summary>a short conversation on a few of the seller's listings so the messages pages have content</summary>
        /// <param name="context">database context used to read the listings and save the messages</param>
        /// <param name="seller">demo seller, answers the buyer's question</param>
        /// <param name="buyer">demo buyer, asks if the listing is still available</param>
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

        /// <summary>reads the elements from the JSON file</summary>
        /// <param name="path">full path of the JSON file</param>
        /// <returns>the elements found, the ones missing the essentials or beyond element 118 are skipped</returns>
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

        /// <summary>finds the element objects, whether the file is a list, an object holding a list, or an object of objects</summary>
        /// <param name="root">the top level value of the JSON file</param>
        /// <returns>the JSON objects that describe one element each</returns>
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

        /// <summary>finds the property ignoring case</summary>
        /// <param name="item">the JSON object to look in</param>
        /// <param name="names">the property names that are accepted</param>
        /// <returns>the value of the first matching property, or null if none matches</returns>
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

        /// <summary>reads a text value</summary>
        /// <param name="item">the JSON object to look in</param>
        /// <param name="names">the property names that are accepted</param>
        /// <returns>the text, or null if the property is missing or is not text</returns>
        private static string? ReadString(JsonElement item, string[] names)
        {
            JsonElement? value = Find(item, names);
            return value?.ValueKind == JsonValueKind.String ? value.Value.GetString() : null;
        }


        /// <summary>reads a number that can be stored as a text, anything after a bracket is ignored, for example 1.008(7)</summary>
        /// <param name="item">the JSON object to look in</param>
        /// <param name="names">the property names that are accepted</param>
        /// <returns>the number, or null if the property is missing or cannot be read as a number</returns>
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


        /// <summary>makes an element with a price range of whole numbers</summary>
        /// <param name="atomicNumber">atomic number of the element</param>
        /// <param name="symbol">chemical symbol of the element</param>
        /// <param name="name">name of the element</param>
        /// <param name="mass">atomic mass of the element</param>
        /// <returns>the element, with a minimum price that grows with the atomic number and a maximum of 25 times the minimum</returns>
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