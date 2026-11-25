//Writen by Maxime Aubin

namespace ElementMarketApp.Models
{
    public class Listing
    {
        public required int Id { get; set; }
        public string SellerId { get; set; }
        public required int ElementId { get; set; }
        public required Element Element { get; set; }
        public required int AvailableQuantity { get; set; }
        public required int PricePerUnit { get; set; }
        public required DateTime ListingDate { get; set; }
    }
}
