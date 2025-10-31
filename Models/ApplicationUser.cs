using Microsoft.AspNetCore.Identity;
namespace StudentTeacherAppointment.Models
{
    public class ApplicationUser : IdentityUser
    {
        // add profile fields if needed
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
