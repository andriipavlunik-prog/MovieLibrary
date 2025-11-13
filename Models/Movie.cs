namespace MovieLibrary.Models
{
    public class Movie
    {
        public int MovieId { get; set; } 
        public string Title { get; set; }
        public int ReleaseYear { get; set; }
        public int Rating { get; set; }

        public int GenreId { get; set; }
        public int DirectorId { get; set; }

        public virtual Genre Genre { get; set; }
        public virtual Director Director { get; set; }
    }
}