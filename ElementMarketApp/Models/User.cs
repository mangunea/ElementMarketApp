
/*
Author: Alessandra Mangune
Purpose of code: define what properities all the users will have
 */

namespace ElementMarketApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
    }
}
