using CRM_Management.Data;
using CRM_Management.Models;
using CRM_Management.Models.ViewModels;
using CRM_Management.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRM_Management.Services;
namespace CRM_Management.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ReportPdfService _pdfService;

        public ReportController(ApplicationDbContext context, ReportPdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        // Report Home Page
        public IActionResult Index()
        {
            var model = new ReportFilterViewModel();

            model.FromDate = DateTime.Today.AddDays(-30);
            model.ToDate = DateTime.Today;

            // Report Types
            model.ReportTypes = new List<SelectListItem>
    {
        new SelectListItem { Text = "-- Select Report --", Value = "" },
        new SelectListItem { Text = "Lead Summary", Value = "LeadSummary" },
        new SelectListItem { Text = "Employee Performance", Value = "EmployeePerformance" },
        new SelectListItem { Text = "Product Summary", Value = "ProductSummary" },
        new SelectListItem { Text = "Call History", Value = "CallHistory" },
        new SelectListItem { Text = "Pending Follow-Up Report", Value = "PendingFollowUpReport" }
    };

            // Employees
            model.Employees = _context.Employees
                .Select(e => new SelectListItem
                {
                    Text = e.Name,
                    Value = e.EmployeeId.ToString()
                }).ToList();

            model.Employees.Insert(0,
                new SelectListItem
                {
                    Text = "All Employees",
                    Value = ""
                });

            // Products
            model.Products = _context.Products
                .Select(p => new SelectListItem
                {
                    Text = p.DisplayName,
                    Value = p.ProductId.ToString()
                }).ToList();

            model.Products.Insert(0,
                new SelectListItem
                {
                    Text = "All Products",
                    Value = ""
                });

            return View(model);
        }

        [HttpPost]
        public IActionResult Index(ReportFilterViewModel model)
        {
            // Reload Dropdowns
            model.ReportTypes = new List<SelectListItem>
    {
        new SelectListItem { Text="-- Select Report --", Value="" },
        new SelectListItem { Text="Lead Summary", Value="LeadSummary"},
        new SelectListItem { Text="Employee Performance", Value="EmployeePerformance"},
        new SelectListItem { Text="Product Summary", Value="ProductSummary"},
        new SelectListItem { Text="Call History", Value="CallHistory"},
        new SelectListItem { Text="Pending Follow-Up Report", Value="PendingFollowUpReport"}
    };

            model.Employees = _context.Employees
                .Select(e => new SelectListItem
                {
                    Text = e.Name,
                    Value = e.EmployeeId.ToString()
                }).ToList();

            model.Employees.Insert(0,
                new SelectListItem
                {
                    Text = "All Employees",
                    Value = ""
                });

            model.Products = _context.Products
                .Select(p => new SelectListItem
                {
                    Text = p.DisplayName,
                    Value = p.ProductId.ToString()
                }).ToList();

            model.Products.Insert(0,
                new SelectListItem
                {
                    Text = "All Products",
                    Value = ""
                });

            // Generate Lead Summary
            if (model.ReportType == "LeadSummary")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var leads = _context.Leads
                    .Where(l =>
                        l.CreatedDate >= fromDate &&
                        l.CreatedDate < toDate)
                    .ToList();

                model.LeadSummary = new LeadSummaryViewModel
                {
                    TotalLeads = leads.Count,

                    NewLeads = leads.Count(x => x.Status == "New"),

                    InterestedLeads = leads.Count(x => x.Status == "Interested"),

                    ConvertedLeads = leads.Count(x => x.Status == "Converted"),

                    RejectedLeads = leads.Count(x => x.Status == "Rejected")
                };
                System.Diagnostics.Debug.WriteLine($"Total Leads : {model.LeadSummary.TotalLeads}");
                System.Diagnostics.Debug.WriteLine($"Interested Leads : {model.LeadSummary.InterestedLeads}");
            }

            // Generate Call History
            if (model.ReportType == "CallHistory")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var query = _context.CallLogs
                    .Include(c => c.Lead)
                    .Include(c => c.Employee)
                    .Where(c => c.CallDate >= fromDate &&
                                c.CallDate < toDate);

                if (model.EmployeeId.HasValue)
                {
                    query = query.Where(c => c.EmployeeId == model.EmployeeId);
                }

                model.CallHistory = query
                    .OrderByDescending(c => c.CallDate)
                    .Select(c => new CallHistoryReportViewModel
                    {
                        CallDate = c.CallDate,
                        CustomerName = c.Lead.CustomerName,
                        EmployeeName = c.Employee.Name,
                        CallStatus = c.CallStatus,
                        LeadStatus = c.Lead.Status,

                        Conversation = _context.Conversations
                            .Where(x => x.LeadId == c.LeadId)
                            .OrderByDescending(x => x.ConversationDate)
                            .Select(x => x.ConversationNotes)
                            .FirstOrDefault(),

                        NextFollowUpDate = _context.FollowUps
                            .Where(x => x.LeadId == c.LeadId)
                            .OrderByDescending(x => x.FollowUpDate)
                            .Select(x => (DateTime?)x.FollowUpDate)
                            .FirstOrDefault()

                    })
                    .ToList();
            }

            // Generate Employee Performance
            if (model.ReportType == "EmployeePerformance")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var callLogs = _context.CallLogs
                    .Include(c => c.Employee)
                    .Where(c => c.CallDate >= fromDate &&
                                c.CallDate < toDate);

                // Filter by Employee (Optional)
                if (model.EmployeeId.HasValue)
                {
                    callLogs = callLogs.Where(c => c.EmployeeId == model.EmployeeId);
                }

                model.EmployeePerformance = callLogs
                    .GroupBy(c => c.Employee.Name)
                    .Select(g => new EmployeePerformanceViewModel
                    {
                        EmployeeName = g.Key,

                        TotalCalls = g.Count(),

                        ConnectedCalls = g.Count(x => x.CallStatus == "Connected"),

                        CallbackCalls = g.Count(x => x.CallStatus == "Call Back Later"),

                        ConvertedCustomers = _context.Leads.Count(l =>
                            l.ConvertedByEmployeeId == g.First().EmployeeId),
                        ConversionRate =
    g.Count(x => x.CallStatus == "Connected") == 0
        ? 0
        : Math.Round(
            (_context.Leads.Count(l =>
                l.ConvertedByEmployeeId == g.First().EmployeeId) * 100.0)
            / g.Count(x => x.CallStatus == "Connected"),
            2)

                    })
                    .OrderByDescending(x => x.TotalCalls)
                    .ToList();
            }

            // Generate Product Summary
            if (model.ReportType == "ProductSummary")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var leads = _context.Leads
                    .Include(l => l.PreferredProduct)
                    .Where(l => l.CreatedDate >= fromDate &&
                                l.CreatedDate < toDate);

                if (model.ProductId.HasValue)
                {
                    leads = leads.Where(l => l.PreferredProductId == model.ProductId);
                }

                var leadList = leads.ToList();

                model.ProductSummary = leadList
                    .GroupBy(l => l.PreferredProductId)
                    .Select(g => new ProductSummaryViewModel
                    {
                        ProductName = g.First().PreferredProduct?.DisplayName ?? "No Product",

                        TotalLeads = g.Count(),

                        InterestedLeads = g.Count(x => x.Status == "Interested"),

                        ConvertedLeads = g.Count(x => x.Status == "Converted")
                    })
                    .OrderByDescending(x => x.TotalLeads)
                    .ToList();
            }
            // Generate Pending Follow-Up Report
            if (model.ReportType == "PendingFollowUpReport")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var followUps = _context.FollowUps
                    .Include(f => f.Employee)
                    .Include(f => f.Lead)
                        .ThenInclude(l => l.PreferredProduct)
                    .Where(f =>
                        f.Status == "Pending" &&
                        f.FollowUpDate >= fromDate &&
                        f.FollowUpDate < toDate);

                // Employee Filter
                if (model.EmployeeId.HasValue)
                {
                    followUps = followUps.Where(f => f.EmployeeId == model.EmployeeId);
                }

                // Product Filter
                if (model.ProductId.HasValue)
                {
                    followUps = followUps.Where(f => f.Lead.PreferredProductId == model.ProductId);
                }

                model.PendingFollowUps = followUps
                    .OrderBy(f => f.FollowUpDate)
                    .Select(f => new PendingFollowUpViewModel
                    {
                        FollowUpDate = f.FollowUpDate,

                        CustomerName = f.Lead.CustomerName,

                        EmployeeName = f.Employee.Name,

                        ProductName = f.Lead.PreferredProduct.DisplayName,

                        LeadStatus = f.Lead.Status,

                        FollowUpStatus = f.Status
                    })
                    .ToList();
            }

            ViewBag.ShowModal = true;

            return View(model);
        }

        [HttpPost]
        public IActionResult DownloadPdf(ReportFilterViewModel model)
        {
            if (model.ReportType == "LeadSummary")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var leads = _context.Leads
                    .Where(l =>
                        l.CreatedDate >= fromDate &&
                        l.CreatedDate < toDate)
                    .ToList();

                var pdf = _pdfService.GenerateLeadSummaryPdf(
                    leads.Count,
                    leads.Count(x => x.Status == "New"),
                    leads.Count(x => x.Status == "Interested"),
                    leads.Count(x => x.Status == "Converted"),
                    leads.Count(x => x.Status == "Rejected"));

                return File(
                    pdf,
                    "application/pdf",
                    "LeadSummaryReport.pdf");
            }
            if (model.ReportType == "CallHistory")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var query = _context.CallLogs
                    .Include(c => c.Employee)
                    .Include(c => c.Lead)
                    .Where(c => c.CallDate >= fromDate &&
                                c.CallDate < toDate);

                if (model.EmployeeId.HasValue)
                {
                    query = query.Where(c => c.EmployeeId == model.EmployeeId);
                }

                var history = query
                    .OrderByDescending(c => c.CallDate)
                    .Select(c => new CallHistoryReportViewModel
                    {
                        CallDate = c.CallDate,

                        CustomerName = c.Lead.CustomerName,

                        EmployeeName = c.Employee.Name,

                        CallStatus = c.CallStatus,

                        LeadStatus = c.Lead.Status,

                        Conversation = _context.Conversations
                            .Where(x => x.LeadId == c.LeadId)
                            .OrderByDescending(x => x.ConversationDate)
                            .Select(x => x.ConversationNotes)
                            .FirstOrDefault(),

                        NextFollowUpDate = _context.FollowUps
                            .Where(x => x.LeadId == c.LeadId)
                            .OrderByDescending(x => x.FollowUpDate)
                            .Select(x => (DateTime?)x.FollowUpDate)
                            .FirstOrDefault()

                    })
                    .ToList();

                var pdf = _pdfService.GenerateCallHistoryPdf(history);

                return File(
                    pdf,
                    "application/pdf",
                    "CallHistoryReport.pdf");
            }
            if (model.ReportType == "EmployeePerformance")
            {            
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var callLogs = _context.CallLogs
                    .Include(c => c.Employee)
                    .Where(c => c.CallDate >= fromDate &&
                                c.CallDate < toDate);

                if (model.EmployeeId.HasValue)
                {
                    callLogs = callLogs.Where(c => c.EmployeeId == model.EmployeeId);
                }

                var employees = callLogs
                    .GroupBy(c => c.Employee)
                    .Select(g => new EmployeePerformanceViewModel
                    {
                        EmployeeName = g.Key.Name,

                        TotalCalls = g.Count(),

                        ConnectedCalls = g.Count(x => x.CallStatus == "Connected"),

                        CallbackCalls = g.Count(x => x.CallStatus == "Call Back Later"),

                        ConvertedCustomers = _context.Leads.Count(l =>
                            l.ConvertedByEmployeeId == g.Key.EmployeeId),

                        ConversionRate =
                            g.Count(x => x.CallStatus == "Connected") == 0
                            ? 0
                            : Math.Round(
                                (_context.Leads.Count(l =>
                                    l.ConvertedByEmployeeId == g.Key.EmployeeId) * 100.0)
                                / g.Count(x => x.CallStatus == "Connected"),
                                2)
                    })
                    .OrderByDescending(x => x.TotalCalls)
                    .ToList();
                var pdf = _pdfService.GenerateEmployeePerformancePdf(employees);

                return File(pdf,
                    "application/pdf",
                    "EmployeePerformanceReport.pdf");
            }
            if (model.ReportType == "ProductSummary")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var leads = _context.Leads
                    .Include(l => l.PreferredProduct)
                    .Where(l => l.CreatedDate >= fromDate &&
                                l.CreatedDate < toDate);

                if (model.ProductId.HasValue)
                {
                    leads = leads.Where(l => l.PreferredProductId == model.ProductId);
                }

                var leadList = leads.ToList();

                var products = leadList
                    .GroupBy(l => l.PreferredProductId)
                    .Select(g => new ProductSummaryViewModel
                    {
                        ProductName = g.First().PreferredProduct?.DisplayName ?? "No Product",

                        TotalLeads = g.Count(),

                        InterestedLeads = g.Count(x => x.Status == "Interested"),

                        ConvertedLeads = g.Count(x => x.Status == "Converted")
                    })
                    .OrderByDescending(x => x.TotalLeads)
                    .ToList();

                var pdf = _pdfService.GenerateProductSummaryPdf(products);

                return File(pdf,
                    "application/pdf",
                    "ProductSummaryReport.pdf");
            }
            if (model.ReportType == "PendingFollowUpReport")
            {
                var fromDate = model.FromDate?.Date;
                var toDate = model.ToDate?.Date.AddDays(1);

                var followUps = _context.FollowUps
                    .Include(f => f.Employee)
                    .Include(f => f.Lead)
                        .ThenInclude(l => l.PreferredProduct)
                    .Where(f =>
                        f.Status == "Pending" &&
                        f.FollowUpDate >= fromDate &&
                        f.FollowUpDate < toDate);

                if (model.EmployeeId.HasValue)
                {
                    followUps = followUps.Where(f => f.EmployeeId == model.EmployeeId);
                }

                if (model.ProductId.HasValue)
                {
                    followUps = followUps.Where(f => f.Lead.PreferredProductId == model.ProductId);
                }

                var pendingFollowUps = followUps
                    .OrderBy(f => f.FollowUpDate)
                    .Select(f => new PendingFollowUpViewModel
                    {
                        FollowUpDate = f.FollowUpDate,

                        CustomerName = f.Lead.CustomerName,

                        EmployeeName = f.Employee.Name,

                        ProductName = f.Lead.PreferredProduct.DisplayName,

                        LeadStatus = f.Lead.Status,

                        FollowUpStatus = f.Status
                    })
                    .ToList();

                var pdf = _pdfService.GeneratePendingFollowUpPdf(pendingFollowUps);

                return File(pdf,
                    "application/pdf",
                    "PendingFollowUpReport.pdf");
            }


            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult ConversationHistory(int leadId)
        {
            var history = _context.CallLogs
                .Where(c => c.LeadId == leadId)
                .OrderByDescending(c => c.CallDate)
                .Select(c => new CallHistoryViewModel
                {
                    CallDate = c.CallDate,

                    CustomerName = c.Lead.CustomerName,

                    EmployeeName = c.Employee.Name,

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

            return View("CallHistory",history);
        }

    }
}