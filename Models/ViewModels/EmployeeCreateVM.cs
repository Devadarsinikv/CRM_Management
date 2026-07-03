using System.ComponentModel.DataAnnotations;

namespace CRM_Management.Models.ViewModels
{
    public class EmployeeCreateVM
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string RoleName { get; set; }
    }
}