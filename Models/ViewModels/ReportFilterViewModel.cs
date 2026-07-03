using CRM_Management.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CRM_Management.ViewModels
{
    public class ReportFilterViewModel
    {
        [Display(Name = "From Date")]
        public DateTime? FromDate { get; set; }

        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }

        public string? ReportType { get; set; }

        public int? EmployeeId { get; set; }

        public int? ProductId { get; set; }

        public List<SelectListItem>? ReportTypes { get; set; }

        public List<SelectListItem>? Employees { get; set; }

        public List<SelectListItem>? Products { get; set; }
        public LeadSummaryViewModel? LeadSummary { get; set; }

        public List<CallHistoryReportViewModel>? CallHistory { get; set; }
        public List<EmployeePerformanceViewModel>? EmployeePerformance { get; set; }
        public List<ProductSummaryViewModel>? ProductSummary { get; set; }
        public List<PendingFollowUpViewModel>? PendingFollowUps { get; set; }
    }
}