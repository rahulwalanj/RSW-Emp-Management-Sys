using System;
using System.ComponentModel.DataAnnotations;

namespace rsw_Emp_Managment.Models
{
    public class QRAttendanceSession
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Token { get; set; }

        // IN or OUT
        [Required]
        public string Type { get; set; }   // "IN" or "OUT"

        [Required]
        public DateTime ValidFrom { get; set; }

        [Required]
        public DateTime ValidTo { get; set; }

        public bool IsActive { get; set; } = true;

        // Who generated it (Admin/HR)
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
