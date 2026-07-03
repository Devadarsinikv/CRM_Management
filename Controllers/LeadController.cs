using CRM_Management.Data;
using CRM_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CRM_Management.Controllers
{
    public class LeadController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public LeadController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string search)
        {
            // Admin -> All Leads
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                var query = _context.Leads
                    .Include(l => l.Employee)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim();

                    query = query.Where(l =>
                        l.Phone.Contains(search));                        
                }

                var allLeads = await query.ToListAsync();

                ViewBag.Search = search;

                return View(allLeads);
            }

            // Logged-in User
            var userId = _userManager.GetUserId(User);

            Console.WriteLine($"Logged UserId : {userId}");

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
            {
                Console.WriteLine("Employee NOT FOUND");
                return View(new List<Lead>());
            }

            Console.WriteLine($"Employee Found : {employee.Name} - {employee.EmployeeId}");

            // Telecaller -> Only Assigned Leads
            var queryLead = _context.Leads
    .Include(l => l.Employee)
    .Where(l => l.AssignedEmployeeId == employee.EmployeeId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                queryLead = queryLead.Where(l =>                   
                    l.Phone.Contains(search) 
                     );
            }

            var myLeads = await queryLead.ToListAsync();

            ViewBag.Search = search;

            return View(myLeads);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {

            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "DisplayName");

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Lead lead)
        {
            try
            {
                lead.Status = "New";
                lead.CreatedDate = DateTime.Now;

                _context.Leads.Add(lead);
                _context.SaveChanges();
                TempData["Success"] = "Lead created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Products = new SelectList(
                    _context.Products,
                    "ProductId",
                    "Model",
                    lead.PreferredProductId);
                return Content(ex.ToString());
            }
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var lead = _context.Leads.Find(id);

            if (lead == null)
                return NotFound();
            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "DisplayName",
                lead.PreferredProductId);

            return View(lead);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Lead lead)
        {
            var existingLead = _context.Leads.Find(lead.LeadId);

            if (existingLead == null)
                return NotFound();

            existingLead.CustomerName = lead.CustomerName;
            existingLead.Phone = lead.Phone;
            existingLead.Email = lead.Email;
            existingLead.City = lead.City;
            existingLead.Status = lead.Status;
            existingLead.AssignedEmployeeId = lead.AssignedEmployeeId;
            existingLead.PreferredProductId = lead.PreferredProductId;
            // New fields
            existingLead.DateOfBirth = lead.DateOfBirth;
            existingLead.Gender = lead.Gender;
            existingLead.Pincode = lead.Pincode;

            // ❌ Don't touch CreatedDate

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));

        }

        public IActionResult Details(int id)
        {
            var lead = _context.Leads
    .Include(l => l.Employee)
    .Include(l => l.PreferredProduct)
    .Include(l => l.Conversations)
        .ThenInclude(c => c.Employee)
    .FirstOrDefault(l => l.LeadId == id);

            if (lead == null)
                return NotFound();

            return View(lead);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Assign(int id)
        {
            var lead = _context.Leads.Find(id);

            if (lead == null)
                return NotFound();

            ViewBag.Employees = _context.Employees.Where(e => e.RoleId == 3).ToList();

            return View(lead);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Assign(int LeadId, int AssignedEmployeeId)
        {
            var lead = _context.Leads.Find(LeadId);

            if (lead == null)
                return NotFound();

            lead.AssignedEmployeeId = AssignedEmployeeId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
