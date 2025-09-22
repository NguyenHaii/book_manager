using System;
using System.ComponentModel.DataAnnotations;

namespace book_manager.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        [Required]
        public string BorrowerName { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; }

        // FK
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
