using CRM_Management.Data;
using CRM_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CRM_Management.Controllers
{
    [Authorize]
    public class CallLogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public CallLogController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Display all call logs
        public async Task<IActionResult> Index()
        {
            // Admin -> All Call Logs
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                var allLogs = await _context.CallLogs
                    .Include(c => c.Lead)
                    .Include(c => c.Employee)
                    .ToListAsync();

                return View(allLogs);
            }

            // Logged-in Identity User Id
            var userId = _userManager.GetUserId(User);

            // Find Employee mapped to this Identity user
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return View(new List<CallLog>());

            // Telecaller / Manager -> Only their own logs
            var myLogs = await _context.CallLogs
                .Include(c => c.Lead)
                .Include(c => c.Employee)
                .Where(c => c.EmployeeId == employee.EmployeeId)
                .ToListAsync();

            return View(myLogs);
        }

        // Create Call Log - GET
        public IActionResult Create(int leadId)
        {
            var lead = _context.Leads
                               .FirstOrDefault(l => l.LeadId == leadId);

            if (lead == null)
            {
                return NotFound();
            }

            CallLog callLog = new CallLog();

            callLog.LeadId = lead.LeadId;

            callLog.EmployeeId = lead.AssignedEmployeeId ?? 0;

            ViewBag.CustomerName = lead.CustomerName;

            ViewBag.EmployeeName = _context.Employees
                .Where(e => e.EmployeeId == lead.AssignedEmployeeId)
                .Select(e => e.Name)
                .FirstOrDefault();

            return View(callLog);
        }

        // Create Call Log - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CallLog callLog)
        {
            if (!ModelState.IsValid)
                return View(callLog);

            // Logged-in Identity User
            var userId = _userManager.GetUserId(User);

            // Find Employee
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return Unauthorized();

            // Security
            callLog.EmployeeId = employee.EmployeeId;

            callLog.CallDate = DateTime.Now;

            _context.CallLogs.Add(callLog);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Call Log Added Successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}