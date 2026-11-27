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
    public class ElementApiController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Element>>> GetAll()
        {
            return await _db.Elements.ToListAsync();
        }


        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Element>> Get(int id)
        {
            var element = await _db.Elements.FindAsync(id);
            return element == null ? NotFound() : element;
        }

        [HttpPost]
        public async Task<ActionResult<Element>> Create(Element element)
        {
            _db.Elements.Add(element);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = element.AtomicNum }, element);
        }
    }
}
