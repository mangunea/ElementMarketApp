/*
 Author: Maxime Aubin
Purpose: 
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    [ApiController]
    [Route("api/elements")]
    public class ElementApiController: ControllerBase
    {
        private readonly AppDbContext _db;
        /// <summary>creates the controller</summary>
        public ElementApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ElementDto>>> GetAll()
        {
            var elements = await _db.Elements.OrderBy(e => e.AtomicNum).ToListAsync();
            return elements.Select(ElementDto.From).ToList();
        }


        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ElementDto>> Get(int id)
        {
            var element = await _db.Elements.FindAsync(id);
            return element == null ? NotFound() : ElementDto.From(element);
        }

    }
}
