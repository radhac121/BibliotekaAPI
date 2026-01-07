using LibraryAPI.DTOs;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers
{

    [ApiController]
    [Route("authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryContext _context;
        public AuthorsController(LibraryContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
            => await _context.Authors
                .Select(a => new AuthorDto(a.id, a.first_name, a.last_name))
                .ToListAsync();
       

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> Get(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var author = await _context.Authors.FindAsync(intId);
            if (author == null) return NotFound();
            return new AuthorDto(author.id, author.first_name, author.last_name);
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateAuthorDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.first_name))
                return BadRequest("First name is required.");
            if (string.IsNullOrWhiteSpace(dto.last_name))
                return BadRequest("Last name is required.");

            var author = new Author { first_name = dto.first_name, last_name = dto.last_name };
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var result = new AuthorDto(author.id, author.first_name, author.last_name);
            return CreatedAtAction(nameof(Get), new { id = author.id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CreateAuthorDto dto)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            if (dto == null)
                return BadRequest("Request body is missing.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var author = await _context.Authors.FindAsync(intId);
            if (author == null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.first_name))
                return BadRequest("First name is required.");
            if (string.IsNullOrWhiteSpace(dto.last_name))
                return BadRequest("Last name is required.");

            author.first_name = dto.first_name;
            author.last_name = dto.last_name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!int.TryParse(id, out var intId) || intId < 1)
                return NotFound("Invalid author id.");

            var author = await _context.Authors.FindAsync(intId);
            if (author == null) return NotFound();
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}