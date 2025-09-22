using Microsoft.AspNetCore.Mvc;
using book_manager.Models;

public class BorrowController : Controller
{
    private readonly AppDbContext _context;

    public BorrowController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult BorrowForm(int bookId)
    {
        var book = _context.Books.Find(bookId);
        return View(book);
    }

    [HttpPost]
    public IActionResult Borrow(int bookId, string borrowerName, DateTime borrowDate)
    {
        var book = _context.Books.Find(bookId);

        if (book.Quantity <= 0)
        {
            TempData["Error"] = "Không thể mượn. Sách đã hết.";
            return RedirectToAction("Index", "Books");
        }

        book.Quantity -= 1;
        _context.Borrows.Add(new Borrow { BookId = bookId, BorrowerName = borrowerName, BorrowDate = borrowDate });
        _context.SaveChanges();

        TempData["Success"] = "Mượn sách thành công!";
        return RedirectToAction("Index", "Books");
    }
}
