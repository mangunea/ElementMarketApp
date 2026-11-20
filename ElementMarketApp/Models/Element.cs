/*
Author: Alessandra Mangune
Purpose of code: define what properities all the elements will have
 */
namespace ElementMarketApp.Models
{
    public class Element
    {
        public int AtomicNum { get; set; }
        public string Symbol { get; set; }
        public string ElementName { get; set; }
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public decimal Mass { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
    }
}
