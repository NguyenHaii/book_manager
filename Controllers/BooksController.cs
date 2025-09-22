using book_manager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System;

public class BooksController : Controller
{
    private readonly AppDbContext _context;
    private const int PageSize = 5;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: List sách, hỗ trợ phân trang và tìm kiếm
    public async Task<IActionResult> Index(string search, int page = 1)
    {
        var query = _context.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(b => b.Name.Contains(search) || b.Author.Contains(search));
        }

        var total = await query.CountAsync();
        var books = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)PageSize);
        ViewBag.CurrentPage = page;
        ViewBag.Search = search;

        return View(books);
    }

    // GET: Hiển thị form tạo sách
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    // POST: Xử lý dữ liệu tạo sách mới
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
        return View(book);
    }

    // Các action khác như Edit, Delete có thể thêm tương tự
}
