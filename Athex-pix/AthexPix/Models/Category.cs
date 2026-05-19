using System.ComponentModel.DataAnnotations;

namespace AthexPix.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Wallpaper> Wallpapers { get; set; } = new List<Wallpaper>();
    }
}
