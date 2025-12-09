using MovieApplication.Domain.DTOs;

namespace MovieApplication.Application
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewReadDto>> GetAllReviews();
        Task<ReviewReadDto> GetReviewById(Guid id);
        Task<ReviewReadDto> CreateReview(ReviewCreateDto dto);
        Task UpdateReview(Guid id, ReviewCreateDto dto);
        Task DeleteReview(Guid id);
    }
}
