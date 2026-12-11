using System.ComponentModel.DataAnnotations;
using QueueGo.BLL.DTOs;

namespace QueueGo.ViewModels
{
    public class BranchFormViewModel
    {
        public int BranchId { get; set; }
        public int BusinessId { get; set; }
        [Required(ErrorMessage = "Branch name is required.")]
        [StringLength(150, ErrorMessage = "Branch name must not exceed 150 characters.")]
        [Display(Name = "Branch name")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250, ErrorMessage = "Address must not exceed 250 characters.")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(20, ErrorMessage = "Phone number must not exceed 20 characters.")]
        [Display(Name = "Phone number")]
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class BranchListViewModel
    {
        public int BusinessId { get; set; }
        public IReadOnlyList<BranchDto> Branches { get; set; } = new List<BranchDto>();
    }
}
