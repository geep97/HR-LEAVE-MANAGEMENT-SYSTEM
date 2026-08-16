using HR_Leave_Management_System.Models;
using HR_Leave_Management_System.Models.ViewModel;
using HR_Leave_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HR_Leave_Management_System.Controllers
{
    [Authorize(Roles = "Worker,Supervisor,HOD,HR,Admin")]
    public class LeaveController : Controller
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(
            ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }


        // =========================================
        // APPLY - GET
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }


            var canApply =
                await _leaveService
                    .CanApplyForLeaveAsync(userId);


            if (!canApply)
            {
                TempData["LeaveError"] =
                    "You cannot apply for leave because you already have a pending or active leave request.";

                return RedirectToAction(
                    "Index",
                    "Home");
            }


            return View(
                new ApplyLeaveViewModel());
        }


        // =========================================
        // APPLY - POST
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(
            ApplyLeaveViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }


            // Check again before submitting.
            //
            // This protects against someone bypassing
            // the dashboard button.

            var canApply =
                await _leaveService
                    .CanApplyForLeaveAsync(userId);


            if (!canApply)
            {
                TempData["LeaveError"] =
                    "You cannot apply for leave because you already have a pending or active leave request.";

                return RedirectToAction(
                    "Index",
                    "Home");
            }


            // Make sure dates exist.

            if (!model.StartDate.HasValue ||
                !model.EndDate.HasValue)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Start date and end date are required.");

                return View(model);
            }


            // End date cannot be before start date.

            if (model.EndDate.Value.Date <
                model.StartDate.Value.Date)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "End date cannot be before start date.");

                return View(model);
            }


            await _leaveService.SubmitLeaveAsync(
                userId,
                model.LeaveType,
                model.StartDate.Value,
                model.EndDate.Value,
                model.Reason);


            TempData["LeaveSuccess"] =
                "Your leave request has been submitted successfully.";


            return RedirectToAction(
                "Index",
                "Home");
        }


        // =========================================
        // CANCEL LEAVE
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(
            int id)
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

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
                TempData["LeaveSuccess"] =
                    "Your pending leave request has been cancelled.";
            }
            else
            {
                TempData["LeaveError"] =
                    "The leave request could not be cancelled.";
            }


            return RedirectToAction(
                "Index",
                "Home");
        }
    }
}