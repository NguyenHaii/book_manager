using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;



namespace book_manager.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }  // nullable

        public List<Book>? Books { get; set; }  // nullable
    }
}
