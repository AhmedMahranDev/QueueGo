using System.ComponentModel.DataAnnotations;

namespace QueueGo.ViewModels
{
    public class IssueTicketViewModel
    {
        public int QueueSessionId { get; set; }

        // TEMPORARY: until the Authentication feature (feature/authentication) is merged,
        // the user id is typed in. Replace with the logged-in user's id once login exists.
        [Required(ErrorMessage = "User id is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "User id must be a positive number.")]
        [Display(Name = "User Id")]
        public int? UserId { get; set; }
    }
}
