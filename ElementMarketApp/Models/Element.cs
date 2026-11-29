/*
Author: Alessandra Mangune
Purpose of code: define what properities all the elements will have
 */
namespace ElementMarketApp.Models
{
    /// <summary>an element of the periodic table that can be sold</summary>
    public class Element
    {
        /// <summary>atomic number of the element, also its primary key</summary>
        public required int AtomicNum { get; set; }
        /// <summary>chemical symbol of the element, for example H</summary>
        public required string Symbol { get; set; }
        /// <summary>name of the element, for example Hydrogen</summary>
        public required string ElementName { get; set; }
        /// <summary>the listings that sell this element</summary>
        public ICollection<Listing> Listings { get; set; } = [];
        /// <summary>atomic mass of the element</summary>
        public required decimal Mass { get; set; }
        /// <summary>lowest price a seller may ask for one unit of the element</summary>
        public required decimal MinPrice { get; set; }
        /// <summary>highest price a seller may ask for one unit of the element</summary>
        public required decimal MaxPrice { get; set; }
    }
}
