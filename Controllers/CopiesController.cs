using LibraryAPI.DTOs;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("copies")]
    public class CopiesController : ControllerBase
    {
        private readonly LibraryContext _context;
        public CopiesController(LibraryContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyDto>>> GetAll()
            => await _context.Copies
                .Select(c => new CopyDto(c.id, c.Bookid))
                .ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<CopyDto>> Get(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var copy = await _context.Copies.FindAsync(intId);
            if (copy == null) return NotFound();
            return new CopyDto(copy.id, copy.Bookid);
        }

        [HttpPost]
        public async Task<ActionResult<CopyDto>> Create([FromBody] CreateCopyDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Bookid < 1)
                return BadRequest("Bookid must be positive.");

            var book = await _context.Books.FindAsync(dto.Bookid);
            if (book == null) return BadRequest("Book not found.");

            var copy = new Copy { Bookid = dto.Bookid };
            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            var result = new CopyDto(copy.id, copy.Bookid);
            return CreatedAtAction(nameof(Get), new { id = copy.id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CreateCopyDto dto)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");
            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var copy = await _context.Copies.FindAsync(intId);
            if (copy == null) return NotFound();

            if (dto.Bookid < 1)
                return BadRequest("Bookid must be a valid positive integer.");

            var book = await _context.Books.FindAsync(dto.Bookid);
            if (book == null) return BadRequest("Book not found.");

            copy.Bookid = dto.Bookid;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var copy = await _context.Copies.FindAsync(intId);
            if (copy == null) return NotFound();
            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
