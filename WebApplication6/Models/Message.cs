namespace WebApplication6.Models
{

    public class Message
    {
        public int Id { get; set; }

        public string Content { get; set; }

        public DateTime SentAt { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }

        public int ChatRoomId { get; set; }
        public virtual ChatRoom ChatRoom { get; set; }
    }
}
