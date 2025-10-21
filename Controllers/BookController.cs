using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Abinash_Sasikumar_Library_Project.DTOs;

namespace Abinash_Sasikumar_Library_Project.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BookController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .ToListAsync();

            var bookDtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                YearPublished = b.YearPublished
            }).ToList();

            return Ok(bookDtos);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> Create(Book book)
        {
            if (book.AuthorId.HasValue)
            {
                var authorExists = await _context.Authors.AnyAsync(a => a.Id == book.AuthorId);
                if (!authorExists)
                    return BadRequest($"Author with ID {book.AuthorId} does not exist.");
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Genre = book.Genre,
                YearPublished = book.YearPublished
            };

            return CreatedAtAction(nameof(GetAll), new { id = book.Id }, bookDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Book updatedBook)
        {
            if (id != updatedBook.Id)
                return BadRequest();

            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            book.Title = updatedBook.Title;
            book.Genre = updatedBook.Genre;
            book.YearPublished = updatedBook.YearPublished;
            book.AuthorId = updatedBook.AuthorId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
