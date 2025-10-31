using System;
using System.ComponentModel.DataAnnotations;

namespace StudentTeacherAppointment.Models

{
    public class TeacherAvailability
    {
        [Key]
        public int AvailabilityId { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public DayOfWeek DayOfWeek { get; set; } // Enum
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        
    }
}
