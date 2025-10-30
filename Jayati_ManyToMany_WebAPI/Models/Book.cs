using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace Jayati_ManyToMany_WebAPI.Models
{
    public class Book
    {     
            [Key]
            public int BookId { get; set; }

            public string Title { get; set; }

            public decimal Price { get; set; }

            // Navigation property — many-to-many
            public ICollection<BookOrder> Orders { get; set; }
    }
}

