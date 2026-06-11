using Microsoft.AspNetCore.SignalR;
using WebApplication6.Models;

namespace WebApplication6.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _db;

        public ChatHub(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task JoinRoom(int roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId.ToString());
        }

        public async Task SendMessage(string userId, int roomId, string message)
        {
            if (string.IsNullOrEmpty(userId))
                return;

            var msg = new Message
            {
                UserId = userId,
                ChatRoomId = roomId,
                Content = message,
                SentAt = DateTime.Now
            };

            _db.Messages.Add(msg);
            await _db.SaveChangesAsync();

            var user = _db.Users.FirstOrDefault(u => u.Id == userId);

            await Clients.Group(roomId.ToString())
                .SendAsync("ReceiveMessage", user.DisplayName, msg.Content, msg.SentAt.ToString("HH:mm"));
        }
    }
}
