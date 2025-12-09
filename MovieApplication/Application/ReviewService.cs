using MovieApplication.Domain;
using MovieApplication.Domain.DTOs;
using MovieApplication.Infrastructure;

namespace MovieApplication.Application
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;
        private readonly IRepository<Movie> _movieRepository;

        public ReviewService(IRepository<Review> reviewRepository, IRepository<Movie> movieRepository)
        {
            _reviewRepository = reviewRepository;
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<ReviewReadDto>> GetAllReviews()
        {
            var reviews = await _reviewRepository.GetAll();
            var reviewDtos = new List<ReviewReadDto>();

            foreach (var r in reviews)
            {
                var movie = await _movieRepository.GetById(r.MovieId);
                reviewDtos.Add(new ReviewReadDto
                {
                    Id = r.Id,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    MovieId = r.MovieId,
                    MovieTitle = movie?.Title
                });
            }

            return reviewDtos;
        }

        public async Task<ReviewReadDto> CreateReview(ReviewCreateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var review = new Review
            {
                Id = Guid.NewGuid(),
                Rating = dto.Rating,
                Comment = dto.Comment,
                MovieId = dto.MovieId
            };

            await _reviewRepository.Add(review);

            var movie = await _movieRepository.GetById(review.MovieId);

            return new ReviewReadDto
            {
                Id = review.Id,
                Rating = review.Rating,
                Comment = review.Comment,
                MovieId = review.MovieId,
                MovieTitle = movie?.Title
            };
        }

        public async Task<ReviewReadDto> GetReviewById(Guid id)
        {
            var review = await _reviewRepository.GetById(id);
            if (review == null)
                throw new KeyNotFoundException($"Review with ID {id} not found.");

            var movie = await _movieRepository.GetById(review.MovieId);

            return new ReviewReadDto
            {
                Id = review.Id,
                Rating = review.Rating,
                Comment = review.Comment,
                MovieId = review.MovieId,
                MovieTitle = movie?.Title
            };
        }

        public async Task UpdateReview(Guid id, ReviewCreateDto dto)
        {
            var review = await _reviewRepository.GetById(id);
            if (review == null)
                throw new KeyNotFoundException($"Review with ID {id} not found.");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.MovieId = dto.MovieId;

            await _reviewRepository.Update(review);
        }

        public async Task DeleteReview(Guid id)
        {
            await _reviewRepository.Delete(id);
        }
    }
}
