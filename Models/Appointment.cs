namespace StudentTeacherAppointment.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public DateTime AppointmentDateTime { get; set; } // store date+time in single field
        public string Purpose { get; set; }
        public string Status { get; set; } // Pending, Confirmed, Cancelled
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
