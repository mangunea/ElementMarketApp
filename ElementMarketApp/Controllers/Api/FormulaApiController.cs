/*
Author: Alessandra Mangune
Purpose: Web api that finds the listing that cover a formula
 */

using ElementMarketApp.Services.SearchServices;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>one chosen listing in a formula result</summary>
    /// <param name="ListingId">id of the chosen listing</param>
    /// <param name="Seller">display name of the seller</param>
    /// <param name="Quantity">number of units taken from this listing</param>
    /// <param name="PricePerUnit">price of one unit in this listing</param>
    public record FormulaPickDto(int ListingId, string Seller, int Quantity, decimal PricePerUnit);
    /// <summary>one element line in a formula result</summary>
    /// <param name="Symbol">chemical symbol of the element</param>
    /// <param name="ElementName">name of the element</param>
    /// <param name="Required">number of atoms of the element the formula needs</param>
    /// <param name="Found">number of units found for sale</param>
    /// <param name="IsSatisfied">true when enough units were found</param>
    /// <param name="Picks">the listings chosen to cover this element</param>
    public record FormulaLineDto(string Symbol, string ElementName, int Required, int Found, bool IsSatisfied, List<FormulaPickDto> Picks);
    /// <summary>the whole formula search result</summary>
    /// <param name="Formula">the formula that was searched</param>
    /// <param name="Error">why the search failed, or null when it worked</param>
    /// <param name="IsComplete">true when every element in the formula can be bought</param>
    /// <param name="TotalCost">cost of buying everything chosen</param>
    /// <param name="Lines">one line for each element in the formula</param>
    public record FormulaResultDto(string Formula, string? Error, bool IsComplete, decimal TotalCost, List<FormulaLineDto> Lines);

    /// <summary>formula search endpoint, open to everyone because buying is checked elsewhere</summary>
    /// <remarks>the search only reads data, buying a formula goes through ChemicalFormulaController</remarks>
    [ApiController]
    [Route("api/formula")]
    public class FormulaApiController : ControllerBase
    {
        /// <summary>formula business logic</summary>
        private readonly IFormulaSearchService _formulaService;

        /// <summary>creates the controller</summary>
        /// <param name="formulaService">formula business logic</param>
        public FormulaApiController(IFormulaSearchService formulaService)
        {
            _formulaService = formulaService;
        }

        /// <summary>GET /api/formula?formula=H2O: searches for the listings that cover a formula</summary>
        /// <param name="formula">the chemical formula to search for, for example H2O</param>
        /// <returns>the result with one line per element, and an error message if the formula is not valid</returns>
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
