using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class GalleryItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
