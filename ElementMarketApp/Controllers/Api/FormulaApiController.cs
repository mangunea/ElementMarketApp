/*
Author: Alessandra Mangune
Purpose: Web api that finds the listing that cover a formula
 */

using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.Services.SearchServices;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers.Api
{
    public class FormulaApiController : ControllerBase
    {
        /// <summary>formula business logic</summary>
        private readonly IFormulaSearchService _formulaService;
        /// <summary>creatsre the controller</summary>
        public FormulaApiController(IFormulaSearchService formulaService)
        {
            _formulaService = formulaService;
        }

    }
}
