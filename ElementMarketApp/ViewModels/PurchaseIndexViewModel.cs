//
// Author Maxime Aubin
//
//

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the purchases page: everything the logged in buyer has bought</summary>
    public class PurchaseIndexViewModel
    {
        /// <summary>the buyer's purchases, newest first</summary>
        public List<Purchase> Purchases { get; set; } = new();
    }
}
