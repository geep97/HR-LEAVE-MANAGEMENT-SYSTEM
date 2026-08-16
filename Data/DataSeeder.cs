using Microsoft.AspNetCore.Identity;
using HR_Leave_Management_System.Models;

namespace HR_Leave_Management_System.Data
{
    public class DataSeeder
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataSeeder(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task SeedAsync()
        {
            await SeedRolesAsync();

            await SeedAdminAsync();

            await SeedHRAsync();

            await SeedHODAsync();

            await SeedSupervisorAsync();

            await SeedWorkerAsync();
        }


        // =========================================
        // ROLES
        // =========================================

        private async Task SeedRolesAsync()
        {
            string[] roles =
            {
                "Admin",
                "HR",
                "HOD",
                "Supervisor",
                "Worker"
            };


            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    var result =
                        await _roleManager.CreateAsync(
                            new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        var errors =
                            string.Join(
                                ", ",
                                result.Errors.Select(
                                    e => e.Description));

                        throw new Exception(
                            $"Failed to create role {role}: {errors}");
                    }
                }
            }
        }


        // =========================================
        // ADMIN
        // =========================================

        private async Task SeedAdminAsync()
        {
            await CreateUserAsync(
                firstName: "System",
                lastName: "Administrator",
                email: "admin@ghanafleet.com",
                password: "Admin@12345",
                role: "Admin");
        }


        // =========================================
        // HR
        // =========================================

        private async Task SeedHRAsync()
        {
            await CreateUserAsync(
                firstName: "Ama",
                lastName: "Mensah",
                email: "hr@ghanafleet.com",
                password: "Hr@12345",
                role: "HR");
        }


        // =========================================
        // HOD
        // =========================================

        private async Task SeedHODAsync()
        {
            await CreateUserAsync(
                firstName: "Kwame",
                lastName: "Asante",
                email: "hod@ghanafleet.com",
                password: "HoD@12345",
                role: "HOD");
        }


        // =========================================
        // SUPERVISOR
        // =========================================

        private async Task SeedSupervisorAsync()
        {
            await CreateUserAsync(
                firstName: "Kofi",
                lastName: "Mensah",
                email: "supervisor@ghanafleet.com",
                password: "Supervisor@12345",
                role: "Supervisor");
        }


        // =========================================
        // WORKER
        // =========================================

        private async Task SeedWorkerAsync()
        {
            await CreateUserAsync(
                firstName: "Ama",
                lastName: "Owusu",
                email: "worker@ghanafleet.com",
                password: "Worker@12345",
                role: "Worker");
        }


        // =========================================
        // CREATE USER
        // =========================================

        private async Task CreateUserAsync(
            string firstName,
            string lastName,
            string email,
            string password,
            string role)
        {
            var existingUser =
                await _userManager.FindByEmailAsync(email);


            if (existingUser != null)
            {
                // Make sure an existing user has the
                // correct role.

                if (!await _userManager.IsInRoleAsync(
                        existingUser,
                        role))
                {
                    await _userManager.AddToRoleAsync(
                        existingUser,
                        role);
                }

                return;
            }


            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,

                FirstName = firstName,
                LastName = lastName,

                EmailConfirmed = true
            };


            var result =
                await _userManager.CreateAsync(
                    user,
                    password);


            if (!result.Succeeded)
            {
                var errors =
                    string.Join(
                        ", ",
                        result.Errors.Select(
                            e => e.Description));

                throw new Exception(
                    $"Failed to seed user {email}: {errors}");
            }


            var roleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    role);


            if (!roleResult.Succeeded)
            {
                var errors =
                    string.Join(
                        ", ",
                        roleResult.Errors.Select(
                            e => e.Description));

                throw new Exception(
                    $"Failed to assign role {role} to {email}: {errors}");
            }
        }
    }
}