using Abinash_Sasikumar_Library_Project.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Abinash_Sasikumar_Library_Project.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<LoanController> _logger;

        public LoanController(LibraryDbContext context, ILogger<LoanController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IEnumerable<Loan>> GetAll()
        {
            return await _context.Loans.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> GetById(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
                return NotFound();

            return Ok(loan);
        }

        [HttpPost]
        public async Task<ActionResult<LoanDto>> Create(Loan newLoan)
        {
            // Check if Book exists
            if (!await _context.Books.AnyAsync(b => b.Id == newLoan.BookId))
                return BadRequest($"Book with ID {newLoan.BookId} does not exist.");

            // Check if User exists
            if (!await _context.Users.AnyAsync(u => u.Id == newLoan.UserId))
                return BadRequest($"User with ID {newLoan.UserId} does not exist.");

            newLoan.LoanDate = DateTime.UtcNow;
            _context.Loans.Add(newLoan);
            await _context.SaveChangesAsync();

            var loanDto = new LoanDto
            {
                Id = newLoan.Id,
                BookId = newLoan.BookId,
                BookTitle = (await _context.Books.FindAsync(newLoan.BookId))?.Title ?? string.Empty,
                UserId = newLoan.UserId,
                UserName = (await _context.Users.FindAsync(newLoan.UserId))?.Name ?? string.Empty,
                LoanDate = newLoan.LoanDate,
                ReturnDate = newLoan.ReturnDate
            };

            return CreatedAtAction(nameof(GetAll), new { id = newLoan.Id }, loanDto);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Loan updatedLoan)
        {
            if (id != updatedLoan.Id)
                return BadRequest();

            if (!await _context.Books.AnyAsync(b => b.Id == updatedLoan.BookId))
                return BadRequest($"Book with ID {updatedLoan.BookId} does not exist.");

            if (!await _context.Users.AnyAsync(u => u.Id == updatedLoan.UserId))
                return BadRequest($"User with ID {updatedLoan.UserId} does not exist.");

            _context.Entry(updatedLoan).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
                return NotFound();

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
    