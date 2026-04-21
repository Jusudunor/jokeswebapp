namespace JokeWebApplication.Models
{
    public class Jokes
    {
        public int Id { get; set; }
        public string JokesQuestion { get; set; }
        public string JokesAnswer { get; set; }
        public string? Profile { get; set; }

        public int Likes { get; set; }
        public int Dislikes { get; set; }

        // Navigation property for comments
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}
