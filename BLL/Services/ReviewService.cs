using QueueGo.BLL.DTOs;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public interface IReviewService
    {
        Task SubmitReviewAsync(CreateReviewDto dto);
        Task<BusinessReviewsSummaryDto> GetBusinessReviewsAsync(int businessId);
    }

    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task SubmitReviewAsync(CreateReviewDto dto)
        {
            if (dto.UserId <= 0 || dto.BusinessId <= 0)
                throw new ArgumentException("UserId and BusinessId must be greater than zero.");

            if (dto.Rating < 1 || dto.Rating > 5)
                throw new ArgumentOutOfRangeException(nameof(dto.Rating), "Rating must be between 1 and 5.");

            if (string.IsNullOrWhiteSpace(dto.Comment))
                throw new ArgumentException("Comment is required.", nameof(dto.Comment));

            if (dto.Comment.Trim().Length > 2000)
                throw new ArgumentException("Comment cannot exceed 2000 characters.", nameof(dto.Comment));

            var alreadyReviewed = await _reviewRepository.HasUserReviewedBusinessAsync(dto.UserId, dto.BusinessId);
            if (alreadyReviewed)
                throw new InvalidOperationException("You have already submitted a review for this business.");

            var review = new Review
            {
                UserId = dto.UserId,
                BusinessId = dto.BusinessId,
                Rating = dto.Rating,
                Comment = dto.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task<BusinessReviewsSummaryDto> GetBusinessReviewsAsync(int businessId)
        {
            if (businessId <= 0)
                throw new ArgumentException("Invalid business ID.", nameof(businessId));

            var reviews = await _reviewRepository.GetByBusinessIdAsync(businessId);
            var (avgRating, totalCount) = await _reviewRepository.GetBusinessRatingSummaryAsync(businessId);

            return new BusinessReviewsSummaryDto
            {
                BusinessId = businessId,
                AverageRating = avgRating,
                TotalReviews = totalCount,
                Reviews = reviews.Select(r => new ReviewItemDto
                {
                    ReviewId = r.ReviewId,
                    UserId = r.UserId,
                    ReviewerName = r.User?.ToString() ?? $"User #{r.UserId}",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList()
            };
        }
    }
}