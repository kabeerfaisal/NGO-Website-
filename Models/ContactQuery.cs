using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class ContactQuery
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public bool Replied { get; set; } = false;

        public string? ReplyMessage { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
