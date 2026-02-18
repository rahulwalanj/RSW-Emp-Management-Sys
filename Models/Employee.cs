using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rsw_Emp_Managment.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }   // FK to Department


        // Navigation property
        [ValidateNever]
        public Department? Department { get; set; }  //Faced issue here, oldcode: public Department Department { get; set; } this made FORM invalid 

        public bool IsActive { get; set; } = true;

        [StringLength(200)]
        public string Address { get; set; }

        // link to Identity user
        public string? ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
