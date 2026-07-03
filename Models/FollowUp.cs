using System.ComponentModel.DataAnnotations;

namespace CRM_Management.Models
{
    public class FollowUp
    {
        public int FollowUpId { get; set; }

        public int LeadId { get; set; }
        public Lead? Lead { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime FollowUpDate { get; set; }

        [Required]
        public string Status { get; set; }

        
    }
}
