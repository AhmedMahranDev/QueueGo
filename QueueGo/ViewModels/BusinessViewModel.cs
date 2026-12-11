using System.ComponentModel.DataAnnotations;

namespace QueueGo.ViewModels
{
    public class BusinessViewModel
    {
        public int BusinessId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(150)]
        [Display(Name = "Business Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Business type is required.")]
        [StringLength(100)]
        [Display(Name = "Business Type")]
        public string BusinessType { get; set; } = string.Empty;
    }
}