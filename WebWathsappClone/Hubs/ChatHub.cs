using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;  // Change from Microsoft.AspNet.SignalR
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using System.Threading.Tasks;
using WebWathsappClone.Data;
using WebWathsappClone.Models;

namespace WebWathsappClone.Hubs  // Add namespace
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string receiverId, string message)
        {
            try
            {
                var senderId = Context.UserIdentifier;

                if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                {
                    await Clients.Caller.SendAsync("Error", "Invalid user IDs");
                    return;
                }

                // Find or create chat
                var chat = await _context.Chats
                    .FirstOrDefaultAsync(c =>
                        (c.User1Id == senderId && c.User2Id == receiverId) ||
                        (c.User1Id == receiverId && c.User2Id == senderId));

                if (chat == null)
                {
                    chat = new Chat
                    {
                        User1Id = senderId,
                        User2Id = receiverId,
                       
                    };
                    _context.Chats.Add(chat);
                    await _context.SaveChangesAsync();
                }

                // Create message
                var newMessage = new Message
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = message,
                    Timestamp = DateTime.Now,
                    ChatId = chat.Id,
                   
                };

                _context.Messages.Add(newMessage);
                await _context.SaveChangesAsync();

                // Prepare response object
                var messageResponse = new
                {
                    id = newMessage.Id,
                    senderId = newMessage.SenderId,
                    content = newMessage.Content,
                    timestamp = newMessage.Timestamp.ToString("G"),
                };

                // Notify both users
                await Clients.User(receiverId).SendAsync("ReceiveMessage", messageResponse);
                await Clients.User(senderId).SendAsync("ReceiveMessage", messageResponse);

            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", $"Failed to send message: {ex.Message}");
            }
        }




        public async Task GetMessages(string chatId)
        {
            var messages = await _context.Messages
                .Where(m => m.ChatId.ToString() == chatId)
                .OrderBy(m => m.Timestamp)
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.SenderId,
                    m.ReceiverId,
                    m.Timestamp,
                  
                })
                .ToListAsync();
            await Clients.Caller.SendAsync("LoadMessages", messages);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);

                // Update user's online status
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.IsOnline = true;
                    await _context.SaveChangesAsync();

                    // Notify contacts
                    var contactIds = await _context.Contacts
                        .Where(uc => uc.OwnerId == userId)
                        .Select(uc => uc.ContactUserId)
                        .ToListAsync();

                    foreach (var contactId in contactIds)
                    {
                        await Clients.User(contactId).SendAsync("UserStatusChanged", userId, true);
                    }
                }

                // Mark all received messages as delivered when user comes online
                var undeliveredMessages = await _context.Messages
                    .Where(m => m.ReceiverId == userId )
                    .ToListAsync();

                foreach (var msg in undeliveredMessages)
                {
                   
                    await Clients.User(msg.SenderId).SendAsync("MessageDelivered", msg.Id);
                }

                await _context.SaveChangesAsync();

            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);

                // Update user's online status
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.IsOnline = false;
                    await _context.SaveChangesAsync();

                    // Notify contacts
                    var contactIds = await _context.Contacts
                        .Where(uc => uc.OwnerId == userId)
                        .Select(uc => uc.ContactUserId)
                        .ToListAsync();

                    foreach (var contactId in contactIds)
                    {
                        await Clients.User(contactId).SendAsync("UserStatusChanged", userId, false);
                    }
                }
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}