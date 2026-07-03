namespace CRM_Management.Models.ViewModels
{
    public class LeadSummaryViewModel
    {
        public int TotalLeads { get; set; }

        public int NewLeads { get; set; }

        public int InterestedLeads { get; set; }

        public int ConvertedLeads { get; set; }

        public int RejectedLeads { get; set; }
    }
}
