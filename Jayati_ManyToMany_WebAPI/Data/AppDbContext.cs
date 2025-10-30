using Microsoft.EntityFrameworkCore;
using Jayati_ManyToMany_WebAPI.Models;

namespace Jayati_ManyToMany_WebAPI.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BookOrder> BookOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define composite key for BookOrder (BookId + OrderId)
            modelBuilder.Entity<BookOrder>()
                .HasKey(bo => new { bo.BookId, bo.OrderId });

            // Define relationships
            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Book)
                .WithMany(b => b.Orders)
                .HasForeignKey(bo => bo.BookId);

            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Order)
                .WithMany(o => o.Books)
                .HasForeignKey(bo => bo.OrderId);
        }
    }
}
