namespace MovieApplication.Domain.DTOs
{
    public class ReviewReadDto
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public Guid MovieId { get; set; }
        public string MovieTitle { get; set; }
    }
}
