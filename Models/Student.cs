using System.ComponentModel.DataAnnotations;

namespace StudentTeacherAppointment.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Navigation
        public ICollection<Appointment> Appointments { get; set; }
    }
}
