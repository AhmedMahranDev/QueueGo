using System.ComponentModel.DataAnnotations;

namespace QueueGo.BLL.DTOs
{
    public class AssignRoleDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Valid User is required.")]
        public int UserId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Valid Role is required.")]
        public int RoleId { get; set; }
    }

    public class CreateReviewDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Valid User is required.")]
        public int UserId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Valid Business is required.")]
        public int BusinessId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Comment is required.")]
        [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters.")]
        public string Comment { get; set; } = string.Empty;
    }

    public class ReviewItemDto
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class BusinessReviewsSummaryDto
    {
        public int BusinessId { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public List<ReviewItemDto> Reviews { get; set; } = new();
    }
}