namespace CRM_Management.Models
{
    public class ReportVM
    {
        // Daily Report
        public int TodayLeads { get; set; }
        public int TodayCalls { get; set; }
        public int TodayFollowUps { get; set; }
        public int TodayConverted { get; set; }
        public int TodayPending { get; set; }

        // Monthly Report
        public int MonthlyLeads { get; set; }
        public int MonthlyConverted { get; set; }
        public int MonthlyRejected { get; set; }
        public int MonthlyCalls { get; set; }
        public int MonthlyFollowUps { get; set; }

        // Performance Report
        public string EmployeeName { get; set; }
        public int AssignedLeads { get; set; }
        public int CallsMade { get; set; }
        public int ConvertedLeads { get; set; }
        public double PerformancePercentage { get; set; }
    }
}