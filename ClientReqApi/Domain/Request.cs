namespace ClientReqApi.Domain;
    public enum Priority { Low, Medium, High }

    public class Request
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public string? Category { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
