namespace JokeWebApplication.Data.Migrations
{
    public class Jokes
    {
        public int Id { get; set; }
        public string JokesQuestion { get; set; }
        public string JoesAnswer { get; set; }

        public int Likes { get; set; }
        public int Dislikes { get; set; }

        public Jokes()
        {
            
        }

    }
}
