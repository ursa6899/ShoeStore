using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Новый";

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}