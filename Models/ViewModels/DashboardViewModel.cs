 
        namespace CRM_Management.ViewModels
    {
        public class DashboardViewModel
        {
            public int TotalLeads { get; set; }

            public int TotalEmployees { get; set; }

            public int TotalProducts { get; set; }

            public int TodayCalls { get; set; }

            public int NewLeads { get; set; }

            public int InterestedLeads { get; set; }

            public int ConvertedLeads { get; set; }

            public int PendingFollowUps { get; set; }
        public int RejectedLeads { get; set; }
        public List<int> MonthlyLeadCounts { get; set; } = new();
        public List<TopEmployeeViewModel> TopEmployees { get; set; }
    = new List<TopEmployeeViewModel>();
    }
    }
 