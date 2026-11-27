/*
 Author: Alessandra Mangune
Purpose: 
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.Services.ListingPurchaseServices
{
    /// <summary>Mminimum and maximum allowed price</summary>
    public readonly record struct PriceRange(decimal Min, decimal Max);

    /// <summary>abstraction for price rules</summary>
    public interface IPriceRange
    {
        /// <summary>gets the allowed range for an element</summary>
        PriceRange GetRange(Element element);
        /// <summary>checks a price against the element's range.</summary>
        bool IsWithinRange(Element element, decimal price);
    }

    /// <summary>default policy where each element has its own min and max price already</summary>
    public class PriceRangePolicy : IPriceRange
    {
        public PriceRange GetRange(Element element) => new(element.MinPrice, element.MaxPrice);
        public bool IsWithinRange(Element element, decimal price)
        {
            PriceRange range = GetRange(element);
            return price >= range.Min && price <= range.Max;
        }
    }
}
