/*
 Author: Maxime Aubin
Purpose: REST API for the per-listing chat thread
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    [ApiController]
    [Route("api/chat")]
    public class ChatApiController(AppDbContext db, UserManager<User> userManager) : ControllerBase
    {
        private readonly AppDbContext _db = db;
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>GET /api/chat/5 — messages on a listing's thread, oldest first.</summary>
        [HttpGet("{listingId:int}")]
        public async Task<ActionResult<IEnumerable<ChatMessageDto>>> GetThread(int listingId)
        {
            if (!await _db.Listings.AnyAsync(l => l.Id == listingId))
            {
                return NotFound();
            }

            List<ChatMessage> messages = await _db.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.ListingId == listingId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            return messages.Select(ChatMessageDto.From).ToList();
        }

        /// <summary>POST /api/chat/5 — send a message on a listing's thread. Body: { "message": "Is this still available?" }</summary>
        [HttpPost("{listingId:int}")]
        public async Task<ActionResult<ChatMessageDto>> Send(int listingId, SendMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { error = "Message cannot be empty." });
            }

            if (!await _db.Listings.AnyAsync(l => l.Id == listingId))
            {
                return NotFound();
            }

            var message = new ChatMessage
            {
                ListingId = listingId,
                BuyerId = _userManager.GetUserId(User)!,
                Message = request.Message.Trim(),
                SentAt = DateTime.UtcNow
            };
            _db.ChatMessages.Add(message);
            //BuyerId is the sender's id; point the Sender shadow foreign key at it so the sender's name loads
            _db.Entry(message).Property("SenderId").CurrentValue = message.BuyerId;
            await _db.SaveChangesAsync();

            await _db.Entry(message).Reference(m => m.Sender).LoadAsync();
            return CreatedAtAction(nameof(GetThread), new { listingId }, ChatMessageDto.From(message));
        }
    }
}
