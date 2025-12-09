using Microsoft.AspNetCore.Mvc;
using MovieApplication.Application;
using MovieApplication.Domain.DTOs;

namespace MovieApplication.Controllers
{
    [ApiController]
    [Route("/reviews")]
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewReadDto>>> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviews();
            return Ok(reviews);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewReadDto>> GetReviewById(Guid id)
        {
            try
            {
                var review = await _reviewService.GetReviewById(id);
                return Ok(review);
            }
            catch (KeyNotFoundException) {
                return NotFound($"Review with ID {id} not found.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ReviewReadDto>> CreateReview([FromBody] ReviewCreateDto reviewCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdReview = await _reviewService.CreateReview(reviewCreateDto);
                return CreatedAtAction(nameof(GetReviewById), new { id = createdReview.Id }, createdReview);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating review: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview(Guid id, [FromBody] ReviewCreateDto reviewCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _reviewService.UpdateReview(id, reviewCreateDto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Review with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating review: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            try
            {
                await _reviewService.DeleteReview(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Review with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting review: {ex.Message}");
            }
        }
    }
}
