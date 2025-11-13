using Microsoft.EntityFrameworkCore;
using MovieLibrary.Models;
using System.IO;

namespace MovieLibrary
{
    public class AppDbContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Director> Directors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=MovieDB.db");
        }
    }
}