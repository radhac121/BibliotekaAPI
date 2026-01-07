using LibraryAPI.DTOs;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;
        public BooksController(LibraryContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
            => await _context.Books
                .Include(b => b.Author)
                .Select(b => new BookDto(
                    b.id,
                    b.title,
                    b.year,
                    new AuthorDto(b.Author.id, b.Author.first_name, b.Author.last_name)
                ))
                .ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> Get(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.id == intId);
            if (book == null) return NotFound();
            return new BookDto(
                book.id,
                book.title,
                book.year,
                new AuthorDto(book.Author.id, book.Author.first_name, book.Author.last_name)
            );
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.title))
                return BadRequest("Title is required.");
            if (dto.year < 0)
                return BadRequest("Year must be non-negative.");
            if (dto.authorId < 1)
                return BadRequest("authorId must be a valid positive integer.");

            var author = await _context.Authors.FindAsync(dto.authorId);
            if (author == null) return BadRequest("Author not found.");

            var book = new Book { title = dto.title, year = dto.year, Authorid = dto.authorId };
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var result = new BookDto(
                book.id,
                book.title,
                book.year,
                new AuthorDto(author.id, author.first_name, author.last_name)
            );
            return CreatedAtAction(nameof(Get), new { id = book.id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CreateBookDto dto)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");
            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _context.Books.FindAsync(intId);
            if (book == null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.title))
                return BadRequest("Title is required.");
            if (dto.year < 0)
                return BadRequest("Year must be non-negative.");
            if (dto.authorId < 1)
                return BadRequest("authorId must be a valid positive integer.");

            var author = await _context.Authors.FindAsync(dto.authorId);
            if (author == null) return BadRequest("Author not found.");

            book.title = dto.title;
            book.year = dto.year;
            book.Authorid = dto.authorId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var book = await _context.Books.FindAsync(intId);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
