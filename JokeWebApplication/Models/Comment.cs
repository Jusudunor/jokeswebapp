namespace JokeWebApplication.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int JokeId { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Jokes? Joke { get; set; }
    }
}
