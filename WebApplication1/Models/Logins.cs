using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    [Table("Logins")]
    public class Login
    {
        public int Id { get; set; }

        public string? Username { get; set; }

        public string? Password { get; set; }
    }
}