using WebApplication6.Models;

namespace WebApplication6.Models
{
    public class ChatRoom
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string? IconUrl { get; set; }

        public List<Message> Messages { get; set; } = new();
    }

}
