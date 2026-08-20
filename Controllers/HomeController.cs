using HR_Leave_Management_System.Data;
using HR_Leave_Management_System.Models;
using HR_Leave_Management_System.Models.ViewModel;
using HR_Leave_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HR_Leave_Management_System.Controllers
{
    [Authorize(Roles = "Worker")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILeaveService _leaveService;

        public HomeController(
            ApplicationDbContext context,
            ILeaveService leaveService)
        {
            _context = context;
            _leaveService = leaveService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var leaveRequests =
                await _context.LeaveRequests
                    .Where(l => l.UserId == userId)
                    .OrderByDescending(l => l.StartDate)
                    .ToListAsync();

            var approvedAnnualLeaveDays =
                leaveRequests
                    .Where(l =>
                        l.LeaveType == LeaveType.Annual &&
                        l.Status == LeaveStatus.Approved)
                    .Sum(l =>
                        (l.EndDate.Date - l.StartDate.Date).Days + 1);

            const int totalAnnualDays = 25;

            var daysRemaining =
                Math.Max(
                    0,
                    totalAnnualDays - approvedAnnualLeaveDays);

            var canApplyForLeave =
                await _leaveService
                    .CanApplyForLeaveAsync(userId);

            var pendingRequestCount =
                leaveRequests.Count(l =>
                    l.Status == LeaveStatus.PendingSupervisor ||
                    l.Status == LeaveStatus.PendingHOD ||
                    l.Status == LeaveStatus.PendingHR);

            var model = new WorkerDashboardViewModel
            {
                TotalAnnualDays = totalAnnualDays,
                DaysUsed = approvedAnnualLeaveDays,
                DaysRemaining = daysRemaining,
                CanApplyForLeave = canApplyForLeave,
                PendingRequestCount = pendingRequestCount,
                LeaveRequests = leaveRequests
            };

            return View(model);
        }
    }
}