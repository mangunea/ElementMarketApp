/*
 Author: Alessandra Mangune
Purpose: the page for the buyer when looking for the listings of a particular element
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the buyer search page</summary>
    public class MarketSearchViewModel
    {
        /// <summary>atomic number searched</summary>
        public int? AtomicNum { get; set; }
        /// <summary>the matching element</summary>
        public Element? Element { get; set; }
        /// <summary>all the active listings for that element</summary>
        public List<Listing> Listing { get; set; } = new();
    }
}
