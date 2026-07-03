using CRM_Management.Models;
using System.ComponentModel.DataAnnotations;

namespace CRM_Management.ViewModels
{
    public class TelecallerModifyViewModel
    {
        // ---------------------------
        // Lead Information
        // ---------------------------
        public int LeadId { get; set; }

        public string? CustomerName { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        
        public string? City { get; set; }
        

        public string? Pincode { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? PreferredProductId { get; set; }

        public string? ProductName { get; set; }

        public string? AssignedEmployee { get; set; }

        // ---------------------------
        // Current Call
        // ---------------------------
        [Required]
        public string? CallStatus { get; set; }
        [Required]
        public string? LeadStatus { get; set; }

        // ---------------------------
        // Conversation
        // ---------------------------
        [Required]
        public string? ConversationNotes { get; set; }

        // ---------------------------
        // Follow Up
        // ---------------------------
        public string? FollowUpStatus { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NextFollowUpDate { get; set; }
    }
}
