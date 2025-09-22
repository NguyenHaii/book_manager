namespace book_manager.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public int Year { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public string ImageUrl { get; set; } = string.Empty;


        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
