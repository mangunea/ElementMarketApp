//Writen by Maxime Aubin

namespace ElementMarketApp.Models
{
    public class Listing
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public int ElementId { get; set; }
        public Element Element { get; set; }
        public int AvailableQuantity { get; set; }
        public int PricePerUnit { get; set; }
        public DateTime ListingDate { get; set; }
    }
}
