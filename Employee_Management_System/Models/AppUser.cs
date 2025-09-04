using Microsoft.AspNetCore.Identity;

namespace Employee_Management_System.Models
{
    public class AppUser : IdentityUser
    {
        public Employee? Employee { get; set; }
    }
}
