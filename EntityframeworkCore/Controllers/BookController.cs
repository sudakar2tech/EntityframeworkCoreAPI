using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EntityframeworkCore.Data;
using EntityframeworkCore.Models;

namespace EntityframeworkCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : Controller
    {
        // Store the database context provided by dependency injection.
        private readonly AppDbContext _context;

        // Receive the database context when ASP.NET creates the controller.
        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // Return every book without tracking changes for this read-only request.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            var books = await _context.Books.AsNoTracking().ToListAsync();
            return View("Book", books);
        }
       
        [HttpGet("SPGetbooks")]
        public async Task<ActionResult<IEnumerable<Book>>> SPGetbooks()
        {
            var books = await _context.Database
                    .SqlQuery<Book>($"EXECUTE dbo.Getbookdetails")
                    .ToListAsync();

            return View("Book", books);

        }

        // Find one book by its ID, or return 404 if it does not exist.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<Book>>> GetBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null)
            {
                return NotFound();
            }

            return View("Book", new[] { book });
        }

        // Add a new book, save it, and return its location and data.
        //async Task<...> lets the server handle other requests while it waits for the database.
        //ActionResult<Book> means it can return a book or an HTTP status such as 400.
        //Book book is filled from your JSON body. [ApiController] makes this automatic.
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        // Update an existing book, or return 404 if its ID is not in the database.
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book book)
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing is null) return NotFound();

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
            existing.Price = book.Price;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Remove a book by ID, or return 404 if it cannot be found.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
