using System.ComponentModel.DataAnnotations;

namespace StudentTeacherAppointment.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Navigation
        public ICollection<Appointment> Appointments { get; set; }
    }

}