using CRM_Management.Data;
using CRM_Management.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM_Management.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardViewModel model = new DashboardViewModel();

            model.TotalLeads = _context.Leads.Count();

            model.TotalEmployees = _context.Employees.Count();

            model.TotalProducts = _context.Products.Count();

            model.TodayCalls = _context.CallLogs
                .Count(c => c.CallDate.Date == DateTime.Today);

            model.NewLeads = _context.Leads
                .Count(l => l.Status == "New");

            model.InterestedLeads = _context.Leads
                .Count(l => l.Status == "Interested");

            model.ConvertedLeads = _context.Leads
                .Count(l => l.Status == "Converted");
            model.RejectedLeads = _context.Leads
    .Count(l => l.Status == "Rejected");

            model.PendingFollowUps = _context.FollowUps
                .Count(f => f.Status == "Pending");
            model.MonthlyLeadCounts = new List<int>();

            for (int month = 1; month <= 12; month++)
            {
                model.MonthlyLeadCounts.Add(
                    _context.Leads.Count(l =>
                        l.CreatedDate.Year == DateTime.Today.Year &&
                        l.CreatedDate.Month == month));
            }

            model.TopEmployees = _context.Employees
    .Select(e => new TopEmployeeViewModel
    {
        EmployeeName = e.Name,

        TotalCalls = _context.CallLogs
            .Count(c => c.EmployeeId == e.EmployeeId),

        ConvertedCustomers = _context.Leads
            .Count(l => l.ConvertedByEmployeeId == e.EmployeeId),

        ConversionRate =
            _context.CallLogs.Count(c => c.EmployeeId == e.EmployeeId) == 0
            ? 0
            : Math.Round(
                (_context.Leads.Count(l => l.ConvertedByEmployeeId == e.EmployeeId) * 100.0) /
                _context.CallLogs.Count(c => c.EmployeeId == e.EmployeeId),
                2)
    })
    .OrderByDescending(x => x.ConvertedCustomers)
    .ThenByDescending(x => x.TotalCalls)
    .Take(5)
    .ToList();

            return View(model);
        }
    }
}
