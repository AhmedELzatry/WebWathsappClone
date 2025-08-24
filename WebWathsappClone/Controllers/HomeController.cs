using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using System.Diagnostics;
using System.Security.Claims;
using WebWathsappClone.Data;
using WebWathsappClone.Hubs;
using WebWathsappClone.Models;

namespace WebWathsappClone.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> hubContext, ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _hubContext = hubContext;
            _context = context;
        }

        public async Task<IActionResult> Index(string userId)
        {
            // If userId is not provided, use the current user's ID


            if (string.IsNullOrEmpty(userId))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            var user = await _context.Users
                .Include(u => u.Contacts)
                .FirstOrDefaultAsync(u => u.Id == userId);


            var contacts = await _context.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Contacts)
                .Include(uc => uc.ContactUser)
                .ToListAsync();

            var homeViewModel = new HomeViewModel
            {
                User = user,
                Contacts = contacts
            };

            return View(homeViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> GetChat(string userId)
        {
            var user1Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try 
            { 
            var chat = await _context.Chats
                .Include(c => c.User1)
                .Include(c => c.User2)
                .Include(c => c.Messages)
                .Where(c => 
                            (c.User1Id == user1Id || c.User2Id == user1Id) 
                        && 
                            (c.User1Id == userId || c.User2Id == userId))

                .OrderByDescending(c => c.Messages.Max(m => m.Timestamp))
                .Select(c => new
                {
                    ChatId = c.Id,
                    OtherUserId = c.User1Id == userId ? c.User2Id : c.User1Id,
                    OtherUserName = c.User1Id == userId ? c.User2.UserName : c.User1.UserName,
                    OtherUserProfilePic = c.User1Id == userId ? c.User2.ProfilePictureUrl : c.User1.ProfilePictureUrl,
                    LastMessage = c.Messages.OrderByDescending(m => m.Timestamp).FirstOrDefault(),
                    UnreadCount = c.Messages.Count(m => m.ReceiverId == userId),
                    Messages = c.Messages.OrderByDescending(m => m.Timestamp)
                })
                .FirstOrDefaultAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(chat);
                }

                // For non-AJAX requests, return a view
                return View("ChatView", chat);
            } 
            catch 
            {
                var chat = new Chat
                {
                    User1Id = userId,
                    User2Id = user1Id
                };
                _context.Chats.Add(chat);
                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(chat);
                }

                // For non-AJAX requests, return a view
                return View("ChatView", chat);
            }
        }




        [HttpPost]
        public async Task<IActionResult> SendMessage(string receiverId, string message)
        {
            try
            {
                var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(receiverId) || string.IsNullOrEmpty(message))
                {
                    return Json(new { success = false, error = "Receiver ID or message is empty" });
                }

                // Let SignalR handle the real-time communication
                // The message will be saved through the Hub

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetMessages(string userId)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Find the chat between these users
                var chat = await _context.Chats
                        .Include(c => c.Messages)
                        .FirstOrDefaultAsync(c =>
                            (c.User1Id == currentUserId && c.User2Id == userId) ||
                            (c.User1Id == userId && c.User2Id == currentUserId));

                if (chat == null)
                {
                    return Json(new List<Models.Message>());
                }

                // Update message status to "Delivered" for messages sent to me
                var messagesToUpdate = await _context.Messages
                    .Where(m => m.ChatId == chat.Id &&
                           m.ReceiverId == currentUserId )
                    .ToListAsync();

               
                await _context.SaveChangesAsync();

                // Get messages with consistent timestamp format
                var messages = await _context.Messages
                    .Where(m => m.ChatId == chat.Id)
                    .OrderBy(m => m.Timestamp) // Order by timestamp for proper display
                    .Select(m => new
                    {
                        id = m.Id,
                        senderId = m.SenderId,
                        content = m.Content,
                        timestamp = m.Timestamp.ToString("G"), // Consistent format
                       
                    })
                    .ToListAsync();

                return Json(messages);
            }
            catch
            {
                return StatusCode(500, "Error loading messages");
            }
        }




       




        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
