using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;


namespace rsw_Emp_Managment.Models
{
    public class ApplicationUser : IdentityUser
    {
        // optional: direct navigation (not required)
        //public int? EmployeeId { get; set; }
        //[ForeignKey("EmployeeId")]
        //public Employee? Employee { get; set; }
    }
}
