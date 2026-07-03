using CRM_Management.Data;
using CRM_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM_Management.Controllers
{
    [Authorize(Roles = "Telecaller")]
    public class ConversationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ConversationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Telecaller")]
        public IActionResult Create(int leadId)
        {
            Conversation conversation = new Conversation();

            conversation.LeadId = leadId;

            return View(conversation);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Telecaller")]
        public async Task<IActionResult> Create(Conversation conversation)
        {
            if (!ModelState.IsValid)
            {
                return View(conversation);
            }

            // Logged-in User Id
            var userId = _userManager.GetUserId(User);

            // Find Employee from ApplicationUserId
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
            {
                return Unauthorized();
            }

            // Automatically fill these values
            conversation.EmployeeId = employee.EmployeeId;
            conversation.ConversationDate = DateTime.Now;

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Conversation saved successfully.";

            return RedirectToAction("Details", "Lead",
                new { id = conversation.LeadId });
        }
    }
}