using CRM_Management.Data;
using CRM_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CRM_Management.Controllers
{
    [Authorize]
    public class FollowUpController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public FollowUpController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager; 
        }

        // Display all Follow-Ups
        public async Task<IActionResult> Index()
        {
            // Admin -> All FollowUps
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                var allFollowUps = await _context.FollowUps
                    .Include(f => f.Lead)
                    .Include(f => f.Employee)
                    .ToListAsync();

                return View(allFollowUps);
            }

            // Logged-in user
            var userId = _userManager.GetUserId(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return View(new List<FollowUp>());

            // Telecaller -> Only My FollowUps
            var myFollowUps = await _context.FollowUps
                .Include(f => f.Lead)
                .Include(f => f.Employee)
                .Where(f => f.EmployeeId == employee.EmployeeId)
                .ToListAsync();

            return View(myFollowUps);
        }

        // Create Follow-Up (GET)
        public IActionResult Create(int leadId)
        {
            var lead = _context.Leads
                               .Include(l => l.Employee)
                               .FirstOrDefault(l => l.LeadId == leadId);

            if (lead == null)
            {
                return NotFound();
            }

            FollowUp followUp = new FollowUp();

            followUp.LeadId = lead.LeadId;
            followUp.EmployeeId = lead.AssignedEmployeeId ?? 0;
            followUp.FollowUpDate = DateTime.Today.AddDays(1);

            ViewBag.CustomerName = lead.CustomerName;
            ViewBag.EmployeeName = lead.Employee?.Name;

            return View(followUp);
        }

        // Create Follow-Up (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FollowUp followUp)
        {
            if (!ModelState.IsValid)
                return View(followUp);

            var userId = _userManager.GetUserId(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return Unauthorized();

            // Security
            followUp.EmployeeId = employee.EmployeeId;

            _context.FollowUps.Add(followUp);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Follow Up Added Successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}