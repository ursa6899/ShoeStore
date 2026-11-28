using System.ComponentModel.DataAnnotations;

namespace ShoeStore.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "Client";
    }
}