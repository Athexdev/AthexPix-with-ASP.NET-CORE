using System.ComponentModel.DataAnnotations;

namespace AthexPix.Models
{
    public class Wallpaper
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Resolution is required")]
        [StringLength(20)]
        public string Resolution { get; set; } = "4K"; // Default to 4K

        [Required(ErrorMessage = "Wallpaper image is required")]
        public string Src { get; set; } = string.Empty; // Image path or URL

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        // Navigation property
        public Category? Category { get; set; }
    }
}
