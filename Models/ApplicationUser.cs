using Microsoft.AspNetCore.Identity;

namespace HR_Leave_Management_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]

        public string FirstName { get; set; } = string.Empty;

        [PersonalData]

        public string LastName { get; set; } = string.Empty;

    }
}
