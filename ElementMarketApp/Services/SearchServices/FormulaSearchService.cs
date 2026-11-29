/*
 Author: Alessandra Mangune
Purpose: to search for the formulas read by the formula reader service
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.SearchServices
{
    /// <summary>units to take from one listing to satisfy a formula</summary>
    public class FormulaPick
    {
        /// <summary>the listing to buy from</summary>
        public Listing Listing { get; set; } = null!;

        /// <summary>units to buy from it</summary>
        public int Quantity { get; set; }

        /// <summary>cost of the pick</summary>
        public decimal Cost => Listing.PricePerUnit * Quantity;
    }

    /// <summary>what is needed and found for one element of the formula.</summary>
    public class FormulaLine
    {
        /// <summary>the element</summary>
        public Element Element { get; set; } = null!;
        /// <summary>the amount the element needs</summary>
        public int Required { get; set; }
        /// <summary>listings chosen, cheapest first</summary>
        public List<FormulaPick> Picks { get; set; } = new();
        /// <summary>units covered by the picks</summary>
        public int Found => Picks.Sum(p => p.Quantity);
        /// <summary>true when enough units are for sale</summary>
        public bool IsSatisfied => Found >= Required;
    }

    /// <summary>the full outcome of a formula search</summary>
    public class FormulaSearchResult
    {
        /// <summary>formula that was searched.</summary>
        public string Formula { get; set; } = string.Empty;
        /// <summary>problem with the formula, if there is</summary>
        public string? Error { get; set; }
        /// <summary>one line per distinct element.</summary>
        public List<FormulaLine> Lines { get; set; } = [];
        /// <summary>true when every element is fully available on the marketplace</summary>
        public bool IsComplete => Error == null && Lines.Count > 0 && Lines.All(l => l.IsSatisfied);
        /// <summary>cost of all picks combined</summary>
        //public decimal TotalCost => Lines.Sum(l => l.Picks.Sum(p => p.Cost));
        //public decimal TotalCost => Lines.Sum((FormulaLine l) => l.Picks.Sum((FormulaPick p) => p.Cost));

        public decimal TotalCost => Lines.Sum(l =>
        {
            static decimal selector(FormulaPick p) => p.Cost;
            return l.Picks.Sum(selector);
        });
    }

    /// <summary>searches the market for everything a formula needs</summary>
    public interface IFormulaSearchService
    {
        /// <summary>parses the formula and picks the cheapest listings</summary>
        /// <param name="formula">the chemical formula to search for, for example H2O</param>
        /// <returns>the result with one line for each element, or an error message if the formula is not valid</returns>
        Task<FormulaSearchResult> SearchAsync(string formula);
    }

    /// <summary>searches the market for everything a formula needs, it takes units from the cheapest listings first</summary>
    /// <param name="context">database context used to read elements and listings</param>
    /// <param name="parser">parser that reads the formula</param>
    public class FormulaSearchService(AppDbContext context, IFormulaParser parser) : ServiceBase(context), IFormulaSearchService
    {
        /// <summary>parser for formulas.</summary>
        private readonly IFormulaParser _parser = parser;

        /// <summary>parses the formula and picks the cheapest listings, the listings are sorted in memory because SQLite cannot sort decimals</summary>
        /// <param name="formula">the chemical formula to search for, for example H2O</param>
        /// <returns>the result with one line for each element, or an error message if the formula is not valid or has an unknown symbol</returns>
        public async Task<FormulaSearchResult> SearchAsync(string formula)
        {
            var result = new FormulaSearchResult { Formula = (formula ?? string.Empty).Trim() };

            IReadOnlyDictionary<string, int> counts;
            try
            {
                counts = _parser.Parse(result.Formula);
            }
            catch (FormatException ex)
            {
                result.Error = ex.Message;
                return result;
            }

            List<string> symbols = [.. counts.Keys];
            List<Element> elements = await _context.Elements.Where(e => symbols.Contains(e.Symbol)).ToListAsync();
            List<string> unknown = [.. symbols.Except(elements.Select(e => e.Symbol))];
            if (unknown.Count > 0)
            {
                result.Error = "Unknown element symbol(s): " + string.Join(", ", unknown);
                return result;
            }

            foreach (string symbol in symbols)
            {
                Element element = elements.First(e => e.Symbol == symbol);
                var line = new FormulaLine { Element = element, Required = counts[symbol] };

                List<Listing> found = await _context.Listings
                    .Include(l => l.Seller)
                    .Where(l => l.ElementId == element.AtomicNum && l.IsActive)
                    .ToListAsync();
                List<Listing> listings = found.OrderBy(l => l.PricePerUnit).ThenBy(l => l.ListingDate).ToList();

                int remaining = line.Required;
                foreach (Listing listing in listings)
                {
                    if (remaining <= 0)
                    {
                        break;
                    }
                    int take = Math.Min(remaining, listing.AvailableQuantity);
                    line.Picks.Add(new FormulaPick { Listing = listing, Quantity = take });
                    remaining -= take;
                }
                result.Lines.Add(line);
            }

            return result;
        }
    }
}
