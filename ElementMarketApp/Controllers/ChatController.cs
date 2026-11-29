/*
 Author: Maxime Aubin
Purpose: serves the chat pages: the inbox of conversations and one listing's message thread
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// the chat pages (the inbox of convos abd the message thread of one listing)
    /// </summary>
    /// <param name="db">database context used to read listings and chat messages</param>
    /// <param name="userManager">identity used to find the signed in user</param>
    public class ChatController(AppDbContext db, UserManager<User> userManager) : Controller
    {
        /// <summary>database context used to read listings and chat messages.</summary>
        private readonly AppDbContext _db = db;
        /// <summary>identity used to find the signed in user.</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>
        /// entry of the chat feature and goes straight to the inobxo
        /// </summary>
        /// <returns>redirect to chatinbox</returns>
        public IActionResult ChatIndex() => RedirectToAction(nameof(ChatInbox));

        /// <summary>
        /// lists every convo the signed in user is a part of (most recent first)
        /// </summary>
        /// <returns>the chatbox view with a list of conversations</returns>
        public async Task<IActionResult> ChatInbox()
        {

            string userId = _userManager.GetUserId(User)!;

            List<ChatMessage> messages = await _db.ChatMessages
                .Include(m => m.Sender)
                .Include(m => m.Listing).ThenInclude(l => l!.Element)
                .Include(m => m.Listing).ThenInclude(l => l!.Seller)
                .Where(m => m.BuyerId == userId || m.Listing!.SellerId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            List<ConversationViewModel> conversations = [.. messages
                .GroupBy(m => m.ListingId)
                .Select(g =>
                {
                    ChatMessage last = g.First();
                    return new ConversationViewModel
                    {
                        ListingId = g.Key,
                        Listing = last.Listing!,
                        OtherUserName = last.BuyerId == userId
                            ? last.Listing?.Seller?.Name ?? "Seller"
                            : last.Sender?.Name ?? "Unknown",
                        LastMessage = last.Message,
                        LastMessageAt = last.SentAt
                    };
                })];

            return View(conversations);
        }

        /// <summary>
        /// shows the message thread on one listing
        /// </summary>
        /// <param name="listingId">id of the listing the convo is about</param>
        /// <returns>chatcoversation view</returns>
        public async Task<IActionResult> ChatConversation(int listingId)
        {

            Listing? listing = await _db.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .FirstOrDefaultAsync(l => l.Id == listingId);
            if (listing == null)
            {
                return NotFound();
            }

            List<ChatMessage> messages = await _db.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.ListingId == listingId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            var model = new ChatViewModel
            {
                Listing = listing,
                Messages = messages,
                CurrentUserId = _userManager.GetUserId(User)!,
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            };
            return View(model);
        }
    }
}
