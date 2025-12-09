using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Domain
{
    public class Genre : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
