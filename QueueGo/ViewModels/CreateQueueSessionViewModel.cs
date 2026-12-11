using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QueueGo.ViewModels
{
    public class CreateQueueSessionViewModel
    {
        [Required(ErrorMessage = "Please choose a service.")]
        [Display(Name = "Service")]
        public int? ServiceId { get; set; }

        [Required(ErrorMessage = "Session date is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Session date")]
        public DateTime? SessionDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Start time is required.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Use the HH:mm format.")]
        [Display(Name = "Start time")]
        public string StartTime { get; set; } = "09:00";

        public List<SelectListItem> Services { get; set; } = new();
    }
}
