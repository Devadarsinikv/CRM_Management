using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_Management.Models
{
    public class Conversation
    {
        public int ConversationId { get; set; }

        [Required]
        public int LeadId { get; set; }

        [ForeignKey("LeadId")]
        public Lead? Lead { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        [Required]
        public string ConversationNotes { get; set; }

        public DateTime ConversationDate { get; set; }
    }
}