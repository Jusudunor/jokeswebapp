using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JokeWebApplication.Models;

namespace JokeWebApplication.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Jokes> Jokes { get; set; } = default!;
        public DbSet<Comment> Comments { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Jokes>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.JokesQuestion).IsRequired();
                b.Property(e => e.JokesAnswer).IsRequired();
            });

            builder.Entity<Comment>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Content).IsRequired();
                b.HasOne(e => e.Joke).WithMany(j => j.Comments).HasForeignKey(e => e.JokeId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
