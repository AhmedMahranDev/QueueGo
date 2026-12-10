using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByBusinessIdAsync(int businessId);
        Task<bool> HasUserReviewedBusinessAsync(int userId, int businessId);
        Task<(double AverageRating, int TotalCount)> GetBusinessRatingSummaryAsync(int businessId);
        Task AddAsync(Review review);
        Task SaveChangesAsync();
    }
}