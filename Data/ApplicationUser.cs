using Microsoft.AspNetCore.Identity;
using CRM_Management.Models;
namespace CRM_Management.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    //public ICollection<Employee>? Employees { get; set; }
}
