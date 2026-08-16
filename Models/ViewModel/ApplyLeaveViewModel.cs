using System.ComponentModel.DataAnnotations;

namespace HR_Leave_Management_System.Models.ViewModel
{
    public class ApplyLeaveViewModel
    {
        [Required(ErrorMessage = "Leave type is required")]
        public LeaveType LeaveType { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        public string Reason { get; set; } = string.Empty;
    }
}