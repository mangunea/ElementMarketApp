/*
 Author: Maxime Aubin
Purpose: REST API that lets the pages read the elements, for example to show an element's price range
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>REST API that lets the pages read the elements, open to everyone and read only</summary>
    [ApiController]
    [Route("api/elements")]
    public class ElementApiController: ControllerBase
    {
        /// <summary>database context used to read the elements</summary>
        private readonly AppDbContext _db;
        /// <summary>creates the controller</summary>
        /// <param name="db">database context used to read the elements</param>
        public ElementApiController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>GET /api/elements: every element, ordered by atomic number</summary>
        /// <returns>the list of all elements</returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ElementDto>>> GetAll()
        {
            var elements = await _db.Elements.OrderBy(e => e.AtomicNum).ToListAsync();
            return elements.Select(ElementDto.From).ToList();
        }

        /// <summary>GET /api/elements/8: one element by its atomic number</summary>
        /// <param name="id">atomic number of the element</param>
        /// <returns>the element, or NotFound if no element has that atomic number</returns>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ElementDto>> Get(int id)
        {
            var element = await _db.Elements.FindAsync(id);
            return element == null ? NotFound() : ElementDto.From(element);
        }

    }
}
