using System.ComponentModel.DataAnnotations;

namespace ShoeStore.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();
    }
}