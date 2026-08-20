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

            var hod = await SeedHODAsync();

            var supervisor = await SeedSupervisorAsync(hod);

            await SeedWorkerAsync(supervisor);
        }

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

        private async Task SeedAdminAsync()
        {
            await CreateUserAsync(
                firstName: "System",
                lastName: "Administrator",
                email: "admin@ghanafleet.com",
                password: "Admin@12345",
                role: "Admin");
        }

        private async Task SeedHRAsync()
        {
            await CreateUserAsync(
                firstName: "Ama",
                lastName: "Mensah",
                email: "hr@ghanafleet.com",
                password: "Hr@12345",
                role: "HR");
        }

        private async Task<ApplicationUser> SeedHODAsync()
        {
            var hod =
                await CreateUserAsync(
                    firstName: "Kwame",
                    lastName: "Asante",
                    email: "hod@ghanafleet.com",
                    password: "HoD@12345",
                    role: "HOD");

            var hr =
                await _userManager.FindByEmailAsync(
                    "hr@ghanafleet.com");

            if (hr != null &&
                hod.SupervisorId != hr.Id)
            {
                hod.SupervisorId = hr.Id;

                var updateResult =
                    await _userManager.UpdateAsync(hod);

                if (!updateResult.Succeeded)
                {
                    var errors =
                        string.Join(
                            ", ",
                            updateResult.Errors.Select(
                                e => e.Description));

                    throw new Exception(
                        $"Failed to assign HR as supervisor for {hod.Email}: {errors}");
                }
            }

            return hod;
        }

        private async Task<ApplicationUser> SeedSupervisorAsync(
            ApplicationUser hod)
        {
            var supervisor =
                await CreateUserAsync(
                    firstName: "Kofi",
                    lastName: "Mensah",
                    email: "supervisor@ghanafleet.com",
                    password: "Supervisor@12345",
                    role: "Supervisor");

            if (supervisor.SupervisorId != hod.Id)
            {
                supervisor.SupervisorId = hod.Id;

                var updateResult =
                    await _userManager.UpdateAsync(supervisor);

                if (!updateResult.Succeeded)
                {
                    var errors =
                        string.Join(
                            ", ",
                            updateResult.Errors.Select(
                                e => e.Description));

                    throw new Exception(
                        $"Failed to assign HOD as supervisor for {supervisor.Email}: {errors}");
                }
            }

            return supervisor;
        }

        private async Task<ApplicationUser> SeedWorkerAsync(
            ApplicationUser supervisor)
        {
            var worker =
                await CreateUserAsync(
                    firstName: "Ama",
                    lastName: "Owusu",
                    email: "worker@ghanafleet.com",
                    password: "Worker@12345",
                    role: "Worker");

            if (worker.SupervisorId != supervisor.Id)
            {
                worker.SupervisorId = supervisor.Id;

                var updateResult =
                    await _userManager.UpdateAsync(worker);

                if (!updateResult.Succeeded)
                {
                    var errors =
                        string.Join(
                            ", ",
                            updateResult.Errors.Select(
                                e => e.Description));

                    throw new Exception(
                        $"Failed to assign supervisor for {worker.Email}: {errors}");
                }
            }

            return worker;
        }

        private async Task<ApplicationUser> CreateUserAsync(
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
                if (!await _userManager.IsInRoleAsync(
                        existingUser,
                        role))
                {
                    var existingRoleResult =
                        await _userManager.AddToRoleAsync(
                            existingUser,
                            role);

                    if (!existingRoleResult.Succeeded)
                    {
                        var errors =
                            string.Join(
                                ", ",
                                existingRoleResult.Errors.Select(
                                    e => e.Description));

                        throw new Exception(
                            $"Failed to assign role {role} to {email}: {errors}");
                    }
                }

                return existingUser;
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

            return user;
        }
    }
}