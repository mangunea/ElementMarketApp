/*
Author: Alessandra Mangune
Purpose: Web api that finds the listing that cover a formula
 */

using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.Services.SearchServices;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>one chosen listing in a formula result</summary>
    public record FormulaPickDto(int ListingId, string Seller, int Quantity, decimal PricePerUnit);
    /// <summary>one element line in a formula result</summary>
    public record FormulaLineDto(string Symbol, string ElementName, int Required, int Found, bool IsSatisfied, List<FormulaPickDto> Picks);
    /// <summary>the whole formula search result</summary>
    public record FormulaResultDto(string Formula, string? Error, bool IsComplete, decimal TotalCost, List<FormulaLineDto> Lines);

    /// <summary>formula search endpoint</summary>
    [ApiController]
    [Route("api/formula")]
    public class FormulaApiController : ControllerBase
    {
        /// <summary>formula business logic</summary>
        private readonly IFormulaSearchService _formulaService;
        /// <summary>creatsre the controller</summary>
        public FormulaApiController(IFormulaSearchService formulaService)
        {
            _formulaService = formulaService;
        }

        /// <summary>searches for a formula</summary>
        [HttpGet]
        public async Task<ActionResult<FormulaResultDto>> Get([FromQuery] string formula)
        {
            var r = await _formulaService.SearchAsync(formula);
            var lines = r.Lines.Select(l => new FormulaLineDto(
                l.Element.Symbol, l.Element.ElementName, l.Required, l.Found, l.IsSatisfied,
                l.Picks.Select(p => new FormulaPickDto(p.Listing.Id, p.Listing.Seller?.Name ?? "Unknown", p.Quantity, p.Listing.PricePerUnit)).ToList())).ToList();
            return Ok(new FormulaResultDto(r.Formula, r.Error, r.IsComplete, r.TotalCost, lines));
        }
    }
}
