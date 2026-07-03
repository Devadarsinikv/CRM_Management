namespace CRM_Management.Models
{
    public class EmployeePerformanceVM
    {
        public string EmployeeName { get; set; }

        public string Role { get; set; }

        public string Phone { get; set; }

        public int AssignedLeads { get; set; }

        public int CallsMade { get; set; }

        public int FollowUps { get; set; }

        public int ConvertedLeads { get; set; }

        public double ConversionRate { get; set; }
    }
}
