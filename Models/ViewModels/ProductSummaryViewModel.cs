namespace CRM_Management.Models.ViewModels
{
    public class ProductSummaryViewModel
    {
        public string ProductName { get; set; }

        public int TotalLeads { get; set; }

        public int InterestedLeads { get; set; }

        public int ConvertedLeads { get; set; }
    }
}
