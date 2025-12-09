using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Domain
{
    public class Review : BaseEntity
    {
        [Required]
        [Range(1, 10)]
        public int Rating { get; set; }

        [MaxLength(100)]
        public string Comment { get; set; }
        public Guid MovieId { get; set; }
        public Movie Movie { get; set; }

    }
}
