using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Models
{
    public class Shoe
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public int? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }

        [NotMapped]
        public bool HasDiscount { get; set; }

        [NotMapped]
        public decimal DiscountedPrice => HasDiscount ? Price * 0.75m : Price;
    }
}