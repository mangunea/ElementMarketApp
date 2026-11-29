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
    /// <summary>REST API for reading and sending the messages of a listing's chat thread</summary>
    /// <param name="db">database context used to read listings and save chat messages</param>
    /// <param name="userManager">identity service used to find the signed in user</param>
    [ApiController]
    [Route("api/chat")]
    public class ChatApiController(AppDbContext db, UserManager<User> userManager) : ControllerBase
    {
        /// <summary>database context used to read listings and save chat messages</summary>
        private readonly AppDbContext _db = db;
        /// <summary>identity service used to find the signed in user</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>GET /api/chat/5: messages on a listing's thread, oldest first</summary>
        /// <param name="listingId">id of the listing whose thread is wanted</param>
        /// <returns>the messages of the thread, or NotFound if the listing does not exist</returns>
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

        /// <summary>POST /api/chat/5: send a message on a listing's thread, body: { "message": "Is this still available?" }</summary>
        /// <param name="listingId">id of the listing whose thread the message is added to</param>
        /// <param name="request">the body of the request, holding the text of the message</param>
        /// <returns>the saved message, BadRequest if the text is empty, or NotFound if the listing does not exist</returns>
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
