//Writen by Maxime Aubin

namespace ElementMarketApp.Models
{
    public class Listing
    {
        /// <summary>[rimary key</summary>
        public required int Id { get; set; }
        /// <summary>idenentity of seller</summary>
        public string SellerId { get; set; } = string.Empty;
        /// <summary>atomic nymber</summary>
        public required int ElementId { get; set; }
        /// <summary>the element sold</summary>
        public required Element Element { get; set; }
        /// <summary>how much they are selling</summary>
        public required int AvailableQuantity { get; set; }
        /// <summary>price per one</summary>
        public required int PricePerUnit { get; set; }
        /// <summary>the date it was created</summary>
        public required DateTime ListingDate { get; set; }
        /// <summary>false if sold out</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>removes if sold and deactivates the listing when empty</summary>
        public void Remove(int amount)
        {
            if (amount <= 0 || amount > AvailableQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            AvailableQuantity -= amount;
            if (AvailableQuantity == 0)
            {
                IsActive = false;
            }
        }
    }
}
