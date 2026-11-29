/*
 Author: Alessandra Mangune
Purpose: the price rules, it decides which prices a seller may ask for an element
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.Services.ListingPurchaseServices
{
    /// <summary>minimum and maximum allowed price</summary>
    /// <param name="Min">lowest allowed price</param>
    /// <param name="Max">highest allowed price</param>
    public readonly record struct PriceRange(decimal Min, decimal Max);

    /// <summary>abstraction for price rules</summary>
    public interface IPriceRange
    {
        /// <summary>gets the allowed range for an element</summary>
        /// <param name="element">the element to get the range for</param>
        /// <returns>the lowest and highest price allowed for the element</returns>
        PriceRange GetRange(Element element);
        /// <summary>checks a price against the element's range</summary>
        /// <param name="element">the element being sold</param>
        /// <param name="price">the price to check</param>
        /// <returns>true if the price is inside the range, the limits included</returns>
        bool IsWithinRange(Element element, decimal price);
    }

    /// <summary>default policy where each element has its own min and max price already</summary>
    public class PriceRangePolicy : IPriceRange
    {
        /// <summary>gets the allowed range for an element, taken from the element's own minimum and maximum</summary>
        /// <param name="element">the element to get the range for</param>
        /// <returns>the lowest and highest price allowed for the element</returns>
        public PriceRange GetRange(Element element) => new(element.MinPrice, element.MaxPrice);

        /// <summary>checks a price against the element's range</summary>
        /// <param name="element">the element being sold</param>
        /// <param name="price">the price to check</param>
        /// <returns>true if the price is inside the range, the limits included</returns>
        public bool IsWithinRange(Element element, decimal price)
        {
            PriceRange range = GetRange(element);
            return price >= range.Min && price <= range.Max;
        }
    }
}
