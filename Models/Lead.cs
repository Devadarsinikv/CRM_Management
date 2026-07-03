using System.ComponentModel.DataAnnotations.Schema;
namespace CRM_Management.Models
{
    public class Lead
    {
        public int LeadId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public string? Pincode { get; set; }

        public string Status { get; set; }

        public int? AssignedEmployeeId { get; set; }
        [ForeignKey("AssignedEmployeeId")]
        public Employee? Employee { get; set; }

        public int? PreferredProductId { get; set; }

        [ForeignKey("PreferredProductId")]
        public Product? PreferredProduct { get; set; }
        public DateTime CreatedDate { get; set; }

        public ICollection<Conversation>? Conversations { get; set; }

        public int? ConvertedByEmployeeId { get; set; }

        public DateTime? ConvertedDate { get; set; }

    }
}
