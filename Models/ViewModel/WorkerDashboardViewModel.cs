using HR_Leave_Management_System.Models;

namespace HR_Leave_Management_System.Models.ViewModel
{
    public class WorkerDashboardViewModel
    {
        

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string FullName =>
            $"{FirstName} {LastName}".Trim();


        

        public int TotalAnnualDays { get; set; }

        public int DaysUsed { get; set; }

        public int DaysRemaining { get; set; }



        public bool CanApplyForLeave { get; set; }

        public int PendingRequestCount { get; set; }


       

        public List<LeaveRequest> LeaveRequests { get; set; } = new();
    }
}