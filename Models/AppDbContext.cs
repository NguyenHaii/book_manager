using Microsoft.EntityFrameworkCore;


namespace book_manager.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Borrow> Borrows { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Thêm Category mẫu
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Science Fiction" },
                new Category { Id = 2, Name = "Fantasy" },
                new Category { Id = 3, Name = "History" }
            );

            // Thêm Book mẫu (với ảnh)
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Name = "Dune", Author = "Frank Herbert", Year = 1965, Quantity = 5, CategoryId = 1, ImageUrl = "/images/dune.jpg" },
                new Book { Id = 2, Name = "Harry Potter", Author = "J.K. Rowling", Year = 1997, Quantity = 10, CategoryId = 2, ImageUrl = "/images/harry_potter.jpg" },
                new Book { Id = 3, Name = "Sapiens", Author = "Yuval Noah Harari", Year = 2011, Quantity = 3, CategoryId = 3, ImageUrl = "/images/sapiens.jpg" }
            );
        }
    }
}
    

