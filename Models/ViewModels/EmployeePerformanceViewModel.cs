namespace CRM_Management.Models.ViewModels
{
    public class EmployeePerformanceViewModel
    {
        public string EmployeeName { get; set; }

        public int TotalCalls { get; set; }

        public int ConnectedCalls { get; set; }

        public int CallbackCalls { get; set; }

        public int ConvertedCustomers { get; set; }

        public double ConversionRate { get; set; }
    }
}
