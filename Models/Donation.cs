using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Donation
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public int CauseId { get; set; }

        [ForeignKey("CauseId")]
        public DonationCause? Cause { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime DonationDate { get; set; } = DateTime.Now;

        public string? TransactionId { get; set; } // Dummy transaction ID

        public string Status { get; set; } = "Success"; // Success, Failed, Pending
    }
}
