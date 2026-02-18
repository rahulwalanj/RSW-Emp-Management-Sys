//using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace rsw_Emp_Managment.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(50)]
        public string DepartmentName { get; set; }

        [Required]
        [StringLength(50)]
        public string Location { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}