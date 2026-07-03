namespace CRM_Management.Models.ViewModels
{
    public class CallHistoryReportViewModel
    {
        public DateTime CallDate { get; set; }

        public string CustomerName { get; set; }

        public string EmployeeName { get; set; }

        public string CallStatus { get; set; }

        public string LeadStatus { get; set; }

        public string Conversation { get; set; }

        public DateTime? NextFollowUpDate { get; set; }
    }
}
