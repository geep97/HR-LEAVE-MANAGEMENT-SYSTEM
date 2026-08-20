using HR_Leave_Management_System.Models.ViewModel;
using HR_Leave_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HR_Leave_Management_System.Controllers
{
    [Authorize(Roles = "Worker,Supervisor,HOD,HR,Admin")]
    public class LeaveController : Controller
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var canApply =
                await _leaveService
                    .CanApplyForLeaveAsync(userId);

            if (!canApply)
            {
                SetMessage(
                    "You cannot apply for leave because you already have a pending or active leave request.",
                    false);

                return RedirectToDashboard();
            }

            return View(new ApplyLeaveViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(
            ApplyLeaveViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var canApply =
                await _leaveService
                    .CanApplyForLeaveAsync(userId);

            if (!canApply)
            {
                SetMessage(
                    "You cannot apply for leave because you already have a pending or active leave request.",
                    false);

                return RedirectToDashboard();
            }

            if (!model.StartDate.HasValue ||
                !model.EndDate.HasValue)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Start date and end date are required.");

                return View(model);
            }

            if (model.EndDate.Value.Date <
                model.StartDate.Value.Date)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date cannot be before start date.");

                return View(model);
            }

            await _leaveService.SubmitLeaveAsync(
                userId,
                model.LeaveType,
                model.StartDate.Value,
                model.EndDate.Value,
                model.Reason);

            SetMessage(
                "Your leave request has been submitted successfully.",
                true);

            return RedirectToDashboard();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var cancelled =
                await _leaveService.CancelLeaveAsync(
                    id,
                    userId);

            if (cancelled)
            {
                SetMessage(
                    "Your pending leave request has been cancelled.",
                    true);
            }
            else
            {
                SetMessage(
                    "The leave request could not be cancelled.",
                    false);
            }

            return RedirectToDashboard();
        }

        private IActionResult RedirectToDashboard()
        {
            if (User.IsInRole("Supervisor"))
            {
                return RedirectToAction(
                    "Index",
                    "Supervisor");
            }

            return RedirectToAction(
                "Index",
                "Home");
        }

        private void SetMessage(
            string message,
            bool success)
        {
            if (User.IsInRole("Supervisor"))
            {
                if (success)
                {
                    TempData["SupervisorSuccess"] = message;
                }
                else
                {
                    TempData["SupervisorError"] = message;
                }

                return;
            }

            if (success)
            {
                TempData["LeaveSuccess"] = message;
            }
            else
            {
                TempData["LeaveError"] = message;
            }
        }
    }
}