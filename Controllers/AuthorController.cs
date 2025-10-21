using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Abinash_Sasikumar_Library_Project.DTOs;

namespace Abinash_Sasikumar_Library_Project.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public AuthorController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
        {
            var authors = await _context.Authors
                .Include(a => a.Books)
                .ToListAsync();

            var authorDtos = authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Bio = a.Bio,
                DateOfBirth = a.DateOfBirth,
                Nationality = a.Nationality,
                Books = a.Books.Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Genre = b.Genre,
                    YearPublished = b.YearPublished
                }).ToList()
            }).ToList();

            return Ok(authorDtos);
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> Create(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var authorDto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                DateOfBirth = author.DateOfBirth,
                Nationality = author.Nationality,
                Books = new List<BookDto>()
            };

            return CreatedAtAction(nameof(GetAll), new { id = author.Id }, authorDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Author updatedAuthor)
        {
            if (id != updatedAuthor.Id)
                return BadRequest();

            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return NotFound();

            author.Name = updatedAuthor.Name;
            author.Bio = updatedAuthor.Bio;
            author.DateOfBirth = updatedAuthor.DateOfBirth;
            author.Nationality = updatedAuthor.Nationality;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books) 
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null)
                return NotFound();

            

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }

}
