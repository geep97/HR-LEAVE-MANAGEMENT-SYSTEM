using System.ComponentModel.DataAnnotations;

namespace HR_Leave_Management_System.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }


        public LeaveType LeaveType { get; set; }

        public string UserId { get; set; } = string.Empty;

     
        public ApplicationUser? User { get; set; }


        public LeaveStatus Status { get; set; }


        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
