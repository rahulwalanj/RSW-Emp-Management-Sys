using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rsw_Emp_Managment.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        // Foreign Key to Employee
        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

        // Attendance Date (one record per day)
        [Required]
        public DateTime Date { get; set; }

        // IN time
        public DateTime? InTime { get; set; }

        // OUT time
        public DateTime? OutTime { get; set; }

        // Optional: Status
        public string Status { get; set; } = "Present";

        // Track creation
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
