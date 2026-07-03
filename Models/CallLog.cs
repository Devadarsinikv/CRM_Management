using System.ComponentModel.DataAnnotations;
namespace CRM_Management.Models
{
    public class CallLog
    {
        public int CallLogId { get; set; }

        public int LeadId { get; set; }
        public Lead? Lead { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime CallDate { get; set; }
        [Required]
        public string CallStatus { get; set; }

        
        

         
    }
}
