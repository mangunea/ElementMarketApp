
/*
Author: Maxime Aubin
Purpose of code: define what properities all the users will have
 */

using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Models
{
    /// <summary>a user of the marketplace, an identity user that also has a display name</summary>
    public class User : IdentityUser
    {
        /// <summary>display name shown to other users</summary>
        public string Name { get; set; } = string.Empty;
    }
}
