/*
 Author: Alessandra Mangune
Purpose: 
 */

using Microsoft.AspNetCore.Mvc;
using ElementMarketApp.Services;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace ElementMarketApp.Controllers
{
    /// <summary>what the seller sees, though it needs login</summary>
    [Authorize]
    public class ListingController : Controller
    {
        
    }
}
