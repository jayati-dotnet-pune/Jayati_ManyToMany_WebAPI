using System.ComponentModel.DataAnnotations;

namespace Jayati_ManyToMany_WebAPI.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public string CustomerName { get; set; }

        public DateTime OrderDate { get; set; }

        // Navigation property — many-to-many
        public ICollection<BookOrder> Books { get; set; }
    }
}
