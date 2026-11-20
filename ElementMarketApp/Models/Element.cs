/*
Author: Alessandra Mangune
Purpose of code: define what properities all the elements will have
 */
namespace ElementMarketApp.Models
{
    public class Element
    {
        public required int AtomicNum { get; set; }
        public required string Symbol { get; set; }
        public required string ElementName { get; set; }
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public required decimal Mass { get; set; }
        public required decimal MinPrice { get; set; }
        public required decimal MaxPrice { get; set; }
    }
}
