using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    [Table("Department")]
    public class Department
    {
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentCode { get; set; }
    }
}