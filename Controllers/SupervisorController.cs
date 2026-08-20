using HR_Leave_Management_System.Data;
using HR_Leave_Management_System.Models;
using HR_Leave_Management_System.Models.ViewModel;
using HR_Leave_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HR_Leave_Management_System.Controllers
{
    [Authorize(Roles = "Supervisor")]
    public class SupervisorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILeaveService _leaveService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SupervisorController(
            ApplicationDbContext context,
            ILeaveService leaveService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _leaveService = leaveService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var myLeaveRequests =
                await _context.LeaveRequests
                    .Where(l => l.UserId == currentUser.Id)
                    .OrderByDescending(l => l.StartDate)
                    .ToListAsync();

            var approvedAnnualLeaveDays =
                myLeaveRequests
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

            var pendingApprovals =
                await _leaveService
                    .GetSupervisorPendingRequestsAsync(
                        currentUser.Id);

            var model = new SupervisorDashboardViewModel
            {
                FirstName = currentUser.FirstName,
                LastName = currentUser.LastName,
                TotalAnnualDays = totalAnnualDays,
                DaysUsed = approvedAnnualLeaveDays,
                DaysRemaining = daysRemaining,
                PendingApprovals = pendingApprovals,
                MyLeaveRequests = myLeaveRequests
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var approved =
                await _leaveService
                    .ApproveAsSupervisorAsync(
                        id,
                        currentUser.Id);

            if (approved)
            {
                TempData["SupervisorSuccess"] =
                    "Leave request approved and forwarded to the HOD.";
            }
            else
            {
                TempData["SupervisorError"] =
                    "The leave request could not be approved.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var rejected =
                await _leaveService
                    .RejectAsSupervisorAsync(
                        id,
                        currentUser.Id);

            if (rejected)
            {
                TempData["SupervisorSuccess"] =
                    "Leave request has been rejected.";
            }
            else
            {
                TempData["SupervisorError"] =
                    "The leave request could not be rejected.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}