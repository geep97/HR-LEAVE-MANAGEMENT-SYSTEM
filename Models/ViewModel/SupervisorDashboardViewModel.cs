using HR_Leave_Management_System.Models;

namespace HR_Leave_Management_System.Models.ViewModel
{
    public class SupervisorDashboardViewModel
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string FullName =>
            $"{FirstName} {LastName}".Trim();

        public int TotalAnnualDays { get; set; }

        public int DaysUsed { get; set; }

        public int DaysRemaining { get; set; }

        public List<LeaveRequest> PendingApprovals { get; set; } = new();

        public List<LeaveRequest> MyLeaveRequests { get; set; } = new();
    }
}