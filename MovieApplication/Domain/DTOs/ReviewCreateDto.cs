using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Domain.DTOs
{
    public class ReviewCreateDto
    {
        public int Rating { get; set; }
        public string Comment { get; set; }
        public Guid MovieId { get; set; }
    }
}
