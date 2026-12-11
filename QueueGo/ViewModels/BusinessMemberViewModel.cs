using System.ComponentModel.DataAnnotations;

namespace QueueGo.ViewModels
{
    public class BusinessMemberViewModel
    {
        [Range(1, int.MaxValue)]
        public int BusinessId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please enter a valid user ID.")]
        [Display(Name = "User ID")]
        public int UserId { get; set; }
    }
}