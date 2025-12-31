using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class NGO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? LogoUrl { get; set; }

        public string? ContactInfo { get; set; }
    }
}
