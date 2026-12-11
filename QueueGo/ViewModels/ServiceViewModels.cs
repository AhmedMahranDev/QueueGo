using System.ComponentModel.DataAnnotations;
using QueueGo.BLL.DTOs;

namespace QueueGo.ViewModels
{
    public class ServiceFormViewModel
    {
        public int ServiceId { get; set; }
        public int BranchId { get; set; }
        [Required(ErrorMessage = "Service name is required.")]
        [StringLength(150, ErrorMessage = "Service name must not exceed 150 characters.")]
        [Display(Name = "Service name")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;
        [Range(1, 600, ErrorMessage = "Average duration must be between 1 and 600 minutes.")]
        [Display(Name = "Average duration (minutes)")]
        public int AverageDuration { get; set; } = 10;
    }

    public class ServiceListViewModel
    {
        public BranchDto Branch { get; set; } = new();
        public IReadOnlyList<ServiceDto> Services { get; set; } = new List<ServiceDto>();
    }
}
