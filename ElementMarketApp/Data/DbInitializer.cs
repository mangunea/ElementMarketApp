/*
Author: Alessandra Mangune
Purpose of code: applies migrations and adds to the element table
*/

using System.Globalization;
using System.Text.Json;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Data
{
    public static class DbInitializer
    {
        private const int _lastKnownElement = 118;
        private static readonly string[] _numberNames = ["atomicNumber", "atomic_number", "number"];
        private static readonly string[] _symbolNames = ["symbol"];
        private static readonly string[] _nameNames = ["name"];
        private static readonly string[] _massNames = ["atomicMass", "atomic_mass", "mass", "atomicWeight", "atomic_weight"];

        //applies the migratiosn when the table is empty
        public static void Initialize(AppDbContext context)
        {
            context.Database.Migrate();
            if (context.Elements.Any())
            {
                return;
            }

            List<Element> elements = LoadFromJson(Path.Combine(AppContext.BaseDirectory, "Data", "elements.json"));

            context.Elements.AddRange(elements.OrderBy(e => e.AtomicNum));
            context.SaveChanges();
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