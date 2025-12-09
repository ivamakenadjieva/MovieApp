
using Microsoft.EntityFrameworkCore;
using MovieApplication.Domain;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MovieApplication.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasIndex(m => m.Title)
                .IsUnique();

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Reviews)
                .WithOne(r => r.Movie)
                .HasForeignKey(r => r.MovieId);


            modelBuilder.Entity<Genre>()
                .HasMany(g => g.Movies)
                .WithMany(m => m.Genres)
                .UsingEntity<Dictionary<string, object>>("MovieGenres");

            // --- Seed Data ---
            // Genres
            var genre1 = new Genre { Id = Guid.NewGuid(), Name = "Action" };
            var genre2 = new Genre { Id = Guid.NewGuid(), Name = "Comedy" };
            modelBuilder.Entity<Genre>().HasData(genre1, genre2);

            // Movies
            var movie1 = new Movie { Id = Guid.NewGuid(), Title = "Action Movie 1" };
            var movie2 = new Movie { Id = Guid.NewGuid(), Title = "Funny Movie 1" };
            modelBuilder.Entity<Movie>().HasData(movie1, movie2);

            // MovieGenres relationship (many-to-many)
            modelBuilder.Entity("MovieGenres").HasData(
                new { MoviesId = movie1.Id, GenresId = genre1.Id },
                new { MoviesId = movie2.Id, GenresId = genre2.Id }
            );

            // Reviews
            var review1 = new Review
            {
                Id = Guid.NewGuid(),
                MovieId = movie1.Id,
                Rating = 8,
                Comment = "Great action scenes!"
            };
            var review2 = new Review
            {
                Id = Guid.NewGuid(),
                MovieId = movie2.Id,
                Rating = 7,
                Comment = "Really funny movie!"
            };
            modelBuilder.Entity<Review>().HasData(review1, review2);

        }
    }
}
