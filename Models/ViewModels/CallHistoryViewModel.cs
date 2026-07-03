namespace CRM_Management.ViewModels
{
    public class CallHistoryViewModel
    {
        public DateTime CallDate { get; set; }
        public string CustomerName { get; set; }

        public string EmployeeName { get; set; }

        public string CallStatus { get; set; }

        public string LeadStatus { get; set; }

        public string ConversationNotes { get; set; }

        public DateTime? FollowUpDate { get; set; }
    }
}