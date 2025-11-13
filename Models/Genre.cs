using System.Collections.Generic;
using System.Windows.Input;

namespace MovieLibrary.Models
{
    public class Genre
    {
        public int GenreId { get; set; } 
        public string Name { get; set; }

        public virtual ICollection<Movie> Movies { get; set; }
    }
}