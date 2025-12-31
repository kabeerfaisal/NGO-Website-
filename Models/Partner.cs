using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class Partner
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? LogoUrl { get; set; }

        public string? WebsiteUrl { get; set; }
    }
}
