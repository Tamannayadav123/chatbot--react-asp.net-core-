namespace backend.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ChatSessionId { get; set; }
        public string? Sender { get; set; }
        public string?  Text { get; set; }
        public DateTime Timestamp { get; set; }
    }
}


