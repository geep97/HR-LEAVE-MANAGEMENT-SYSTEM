using HR_Leave_Management_System.Models;

namespace HR_Leave_Management_System.Services
{
    public interface ILeaveService
    {
        Task SubmitLeaveAsync(
            string userId,
            LeaveType leaveType,
            DateTime startDate,
            DateTime endDate,
            string reason);

        Task<bool> CanApplyForLeaveAsync(
            string userId);

        Task<bool> CancelLeaveAsync(
            int leaveRequestId,
            string userId);

        Task<List<LeaveRequest>> GetSupervisorPendingRequestsAsync(
            string supervisorId);

        Task<bool> ApproveAsSupervisorAsync(
            int leaveRequestId,
            string supervisorId);

        Task<bool> RejectAsSupervisorAsync(
            int leaveRequestId,
            string supervisorId);
    }
}