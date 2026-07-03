
using CRM_Management.Data;
using CRM_Management.Models;
using CRM_Management.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM_Management.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public EmployeeController(
   ApplicationDbContext context,
   UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;     
        }
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }
    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {         
                return View(employee);
            }

            // Check whether email already exists
            var existingUser = await _userManager.FindByEmailAsync(employee.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email already exists.");

                return View(employee);
            }

            // Create Identity User
            ApplicationUser user = new ApplicationUser
            {
                UserName = employee.Email,
                Email = employee.Email,
                PhoneNumber = employee.Phone
            };

            var result = await _userManager.CreateAsync(user, employee.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(employee);
            }

            // Convert RoleId to Role Name
            string roleName = employee.RoleId switch
            {
                1 => "Admin",
                2 => "Manager",
                3 => "Telecaller",
                _ => "Telecaller"
            };

            // Assign Identity Role
            await _userManager.AddToRoleAsync(user, roleName);

            // Link Employee with Identity User
            employee.ApplicationUserId = user.Id;

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee Created Successfully";

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            // Get old employee
            var existingEmployee = await _context.Employees.FindAsync(employee.EmployeeId);

            if (existingEmployee == null)
                return NotFound();

            // Update Employee table
            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.RoleId = employee.RoleId;

            // Update Identity User
            if (!string.IsNullOrEmpty(existingEmployee.ApplicationUserId))
            {
                var user = await _userManager.FindByIdAsync(existingEmployee.ApplicationUserId);

                if (user != null)
                {
                    user.Email = employee.Email;
                    user.UserName = employee.Email;
                    user.PhoneNumber = employee.Phone;

                    await _userManager.UpdateAsync(user);
                    // Remove old role
                    var currentRoles = await _userManager.GetRolesAsync(user);

                    if (currentRoles.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    }

                    // Assign new role
                    string newRole = employee.RoleId switch
                    {
                        1 => "Admin",
                        2 => "Manager",
                        3 => "Telecaller",
                        _ => "Telecaller"
                    };

                    await _userManager.AddToRoleAsync(user, newRole);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee Updated Successfully";

            return RedirectToAction(nameof(Index));
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return RedirectToAction(nameof(Index));

            // Step 1 : Check whether employee has assigned leads
            bool hasLeads = await _context.Leads
                .AnyAsync(l => l.AssignedEmployeeId == id);

            if (hasLeads)
            {
                TempData["Error"] =
                    "Cannot delete employee. Please reassign all leads first.";

                return RedirectToAction(nameof(Index));
            }

            // Step 2 : Delete Identity User
            if (!string.IsNullOrEmpty(employee.ApplicationUserId))
            {
                var user = await _userManager.FindByIdAsync(employee.ApplicationUserId);

                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
            }

            // Step 3 : Delete Employee
            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
