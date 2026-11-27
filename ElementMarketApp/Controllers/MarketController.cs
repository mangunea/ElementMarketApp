/*
 Author: Alessandra Mangune
Purpose: 
 */

using ElementMarketApp.Services.SearchServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class MarketController : Controller
    {
        private readonly IElementSearchService _searchService;
        public MarketController(IElementSearchService searchService)
        {
            _searchService = searchService;
        }
        public async Task<IActionResult> MarketIndex(int? atomicNum)
        {
            var model = new MarketSearchViewModel
            {
                AtomicNum = atomicNum
            };
            if(atomicNum.HasValue)
            {
                model.Element = await _searchService.FindByAtomicNumberAsync(atomicNum.Value);
            }
            return View(model);
        }
    }
}
