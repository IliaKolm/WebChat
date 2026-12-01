namespace WebChat.Models
{
    public class MessageModel
    {
        public Guid Id { get; set; }

        public string Room { get; set; } = "public";

        public DateTime SentAt { get; set; }

        public string Date { get; set; } = "";

        public string? User { get; set; }

        public string Message { get; set; } = "";
    }
}
