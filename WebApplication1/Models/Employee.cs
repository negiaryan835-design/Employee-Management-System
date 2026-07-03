using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    

namespace EmployeeManagement.Models
{
    [Table("employeedb")]
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        public string? EmployeeName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Department { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }
        public string? Gender { get; set; }
        public bool IsPermanent { get; set; }
        public DateTime JoiningDate { get; set; }
        public string? Address { get; set; }
    }
}