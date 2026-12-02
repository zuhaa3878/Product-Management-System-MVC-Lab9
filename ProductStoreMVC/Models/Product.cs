using System.ComponentModel.DataAnnotations;

namespace ProductStoreMVC.Models
{
    // Product entity of the Product Store (SMT Lab 09 by Zoha Irfan).
    // ImagePath stores the path of the uploaded photo, e.g. /uploads/abc123.jpg
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product title is required.")]
        [StringLength(50, ErrorMessage = "Title can be at most 50 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(40)]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250, ErrorMessage = "Description can be at most 250 characters.")]
        public string Description { get; set; } = string.Empty;

        [StringLength(255)]
        public string ImagePath { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public int Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
