/*
Author: Maxime Aubin
Prupose: reads the current user's id when signed in
 */

using System.Security.Claims;

namespace ElementMarketApp.ViewModels
{
    /// <summary>extension methods for claims[rinciple</summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>gets the identity user id of the signed-in user</summary>
        public static string GetUserId(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("User is not signed in.");
    }
}
