using CRM_Management.Data;
using CRM_Management.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRM_Management.Models;
using Microsoft.AspNetCore.Identity;
namespace CRM_Management.Controllers
{
    [Authorize(Roles = "Telecaller")]
    public class TelecallerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public TelecallerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Modify(int id)
        {
            var lead = _context.Leads
                .Include(l => l.Employee)
                .Include(l => l.PreferredProduct)
                .FirstOrDefault(l => l.LeadId == id);

            if (lead == null)
                return NotFound();

            TelecallerModifyViewModel model = new TelecallerModifyViewModel
            {
                LeadId = lead.LeadId,
                CustomerName = lead.CustomerName,
                Phone = lead.Phone,
                Email = lead.Email,            
                Gender = lead.Gender,
                DateOfBirth = lead.DateOfBirth,
                City = lead.City,
                Pincode = lead.Pincode,
                CreatedDate = lead.CreatedDate,

                PreferredProductId = lead.PreferredProductId,
                ProductName = lead.PreferredProduct?.DisplayName,

                AssignedEmployee = lead.Employee?.Name,

                // Show current lead status
                LeadStatus = lead.Status
            };

            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "DisplayName",
                lead.PreferredProductId);

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Modify(TelecallerModifyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key} : {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");

                return Content(string.Join("<br/>", errors));
            }

            var lead = await _context.Leads
                .FirstOrDefaultAsync(l => l.LeadId == model.LeadId);

            if (lead == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return Unauthorized();

            // Update Lead
            lead.Status = model.LeadStatus;
            if (model.LeadStatus == "Converted")
            {
                lead.ConvertedByEmployeeId = employee.EmployeeId;
                lead.ConvertedDate = DateTime.Now;
            }
            else
            {
                lead.ConvertedByEmployeeId = null;
                lead.ConvertedDate = null;
            }
            lead.PreferredProductId = model.PreferredProductId;
            Conversation conversation = new Conversation
            {
                LeadId = lead.LeadId,
                EmployeeId = employee.EmployeeId,
                ConversationDate = DateTime.Now,
                ConversationNotes = model.ConversationNotes
            };

            _context.Conversations.Add(conversation);
            CallLog callLog = new CallLog
            {
                LeadId = lead.LeadId,
                EmployeeId = employee.EmployeeId,
                CallDate = DateTime.Now,
                CallStatus = model.CallStatus
            };

            _context.CallLogs.Add(callLog);
            FollowUp followUp = new FollowUp
            {
                LeadId = lead.LeadId,
                EmployeeId = employee.EmployeeId,
                FollowUpDate = model.NextFollowUpDate ?? DateTime.Now,
                Status = model.LeadStatus == "Converted"
                ? "Completed"
                : model.FollowUpStatus
            };

            _context.FollowUps.Add(followUp);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Lead updated successfully.";

            return RedirectToAction(nameof(Modify),
                new { id = model.LeadId });
        }
        public IActionResult CallHistory(int id)
        {
            var history = _context.CallLogs
                .Where(c => c.LeadId == id)
                .OrderByDescending(c => c.CallDate)
                .Select(c => new CallHistoryViewModel
                {
                    CallDate = c.CallDate,

                    CallStatus = c.CallStatus,

                    LeadStatus = c.Lead.Status,

                    ConversationNotes = _context.Conversations
                        .Where(x => x.LeadId == c.LeadId)
                        .OrderByDescending(x => x.ConversationDate)
                        .Select(x => x.ConversationNotes)
                        .FirstOrDefault(),

                    FollowUpDate = _context.FollowUps
                        .Where(x => x.LeadId == c.LeadId)
                        .OrderByDescending(x => x.FollowUpDate)
                        .Select(x => (DateTime?)x.FollowUpDate)
                        .FirstOrDefault()

                })
                .ToList();

            return View(history);
        }
    }
}