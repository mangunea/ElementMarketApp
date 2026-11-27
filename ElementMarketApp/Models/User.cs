
/*
Author: Maxime Aubin
Purpose of code: define what properities all the users will have
 */

using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Models
{
    public class User : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
    }
}
