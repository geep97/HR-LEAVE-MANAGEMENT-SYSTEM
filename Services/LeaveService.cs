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

        public async Task<bool> CanApplyForLeaveAsync(string userId)
        {
            var today = DateTime.Today;

            var hasBlockingLeave =
                await _context.LeaveRequests
                    .AnyAsync(l =>
                        l.UserId == userId &&
                        (
                            l.Status == LeaveStatus.PendingSupervisor ||
                            l.Status == LeaveStatus.PendingHOD ||
                            l.Status == LeaveStatus.PendingHR ||
                            (
                                l.Status == LeaveStatus.Approved &&
                                l.EndDate.Date >= today
                            )
                        ));

            return !hasBlockingLeave;
        }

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
                Status = LeaveStatus.PendingSupervisor
            };

            _context.LeaveRequests.Add(leaveRequest);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> CancelLeaveAsync(
            int leaveRequestId,
            string userId)
        {
            var leaveRequest =
                await _context.LeaveRequests
                    .FirstOrDefaultAsync(l =>
                        l.Id == leaveRequestId &&
                        l.UserId == userId);

            if (leaveRequest == null)
            {
                return false;
            }

            if (leaveRequest.Status != LeaveStatus.PendingSupervisor &&
                leaveRequest.Status != LeaveStatus.PendingHOD &&
                leaveRequest.Status != LeaveStatus.PendingHR)
            {
                return false;
            }

            _context.LeaveRequests.Remove(leaveRequest);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<LeaveRequest>> GetSupervisorPendingRequestsAsync(
            string supervisorId)
        {
            return await _context.LeaveRequests
                .Include(l => l.User)
                .Where(l =>
                    l.Status == LeaveStatus.PendingSupervisor &&
                    l.User != null &&
                    l.User.SupervisorId == supervisorId)
                .OrderBy(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<bool> ApproveAsSupervisorAsync(
            int leaveRequestId,
            string supervisorId)
        {
            var leaveRequest =
                await _context.LeaveRequests
                    .Include(l => l.User)
                    .FirstOrDefaultAsync(l =>
                        l.Id == leaveRequestId &&
                        l.Status == LeaveStatus.PendingSupervisor &&
                        l.User != null &&
                        l.User.SupervisorId == supervisorId);

            if (leaveRequest == null)
            {
                return false;
            }

            leaveRequest.Status = LeaveStatus.PendingHOD;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectAsSupervisorAsync(
            int leaveRequestId,
            string supervisorId)
        {
            var leaveRequest =
                await _context.LeaveRequests
                    .Include(l => l.User)
                    .FirstOrDefaultAsync(l =>
                        l.Id == leaveRequestId &&
                        l.Status == LeaveStatus.PendingSupervisor &&
                        l.User != null &&
                        l.User.SupervisorId == supervisorId);

            if (leaveRequest == null)
            {
                return false;
            }

            leaveRequest.Status = LeaveStatus.Rejected;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}