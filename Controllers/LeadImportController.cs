using CRM_Management.Data;
using CRM_Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
namespace CRM_Management.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LeadImportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeadImportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Search(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return View();
            phone = phone.Trim();
            var lead = _context.Leads
        .Include(l => l.Employee)
        .FirstOrDefault(x => x.Phone == phone);

            return View(lead);
        }


        public IActionResult UploadCsv()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a CSV file.";
                return View();
            }

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                bool isHeader = true;
                int importedCount = 0;
                int duplicateCount = 0;

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();

                    if (isHeader)
                    {
                        isHeader = false;
                        continue;
                    }

                    var values = line.Split(',');
                    string productName = values[4].Trim();
                    var product = _context.Products
    .FirstOrDefault(p => p.Model == productName);
                    var existingLead = _context.Leads
   .FirstOrDefault(x => x.Phone == values[1].Trim());

                    if (existingLead == null)
                    {
                        Lead lead = new Lead
                        {
                            CustomerName = values[0].Trim(),
                            Phone = values[1].Trim(),
                            Email = values[2].Trim(),
                            City = values[3].Trim(),

                            PreferredProductId = product?.ProductId,

                            Status = "New",
                            CreatedDate = DateTime.Now
                        };

                        _context.Leads.Add(lead);
                        importedCount++;
                    }
                    else
                    {
                        duplicateCount++;
                    }
                }
                await _context.SaveChangesAsync();

                TempData["Success"] =
        $"{importedCount} Leads Imported. {duplicateCount} Duplicate Leads Skipped.";

                return RedirectToAction("Index", "Lead");
            }
        }
         
    }
}
