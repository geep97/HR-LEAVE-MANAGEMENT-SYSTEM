using HR_Leave_Management_System.Data;
using HR_Leave_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace HR_Leave_Management_System.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ApplicationDbContext _context;

        public LeaveService(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================
        // CHECK IF USER CAN APPLY
        // =========================================

        public async Task<bool> CanApplyForLeaveAsync(string userId)
        {
            var today = DateTime.Today;

            var hasBlockingLeave =
                await _context.LeaveRequests
                    .AnyAsync(l =>
                        l.UserId == userId &&
                        (
                            l.Status == LeaveStatus.Pending ||

                            (
                                l.Status == LeaveStatus.Approved &&
                                l.EndDate.Date >= today
                            )
                        ));

            return !hasBlockingLeave;
        }


        // =========================================
        // SUBMIT LEAVE
        // =========================================

        public async Task SubmitLeaveAsync(
            string userId,
            LeaveType leaveType,
            DateTime startDate,
            DateTime endDate,
            string reason)
        {
            var leaveRequest = new LeaveRequest
            {
                UserId = userId,
                LeaveType = leaveType,
                StartDate = startDate,
                EndDate = endDate,
                Reason = reason,
                Status = LeaveStatus.Pending
            };

            _context.LeaveRequests.Add(leaveRequest);

            await _context.SaveChangesAsync();
        }


        // =========================================
        // CANCEL LEAVE
        // =========================================

        public async Task<bool> CancelLeaveAsync(
            int leaveRequestId,
            string userId)
        {
            var leaveRequest =
                await _context.LeaveRequests
                    .FirstOrDefaultAsync(l =>
                        l.Id == leaveRequestId &&
                        l.UserId == userId);

            // Request does not exist or does not belong
            // to the current user.
            if (leaveRequest == null)
            {
                return false;
            }


            // Only pending requests can be cancelled.
            if (leaveRequest.Status != LeaveStatus.Pending)
            {
                return false;
            }


            _context.LeaveRequests.Remove(leaveRequest);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}