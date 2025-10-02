using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("books")]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BookController(AppDbContext context)
        {
            _context = context;
        }

        //POST 
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] Book book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }

        //GET
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _context.books.ToListAsync();
            return Ok(books);
        }


        // GET /books/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            var book = await _context.books.FindAsync(id);
            if (book == null)
            {
                return NotFound(new { error = "Not Found", message = $"Book with id {id} not found" });
            }

            return Ok(book);
        }

        // PUT /books/{id}
        [HttpPut("{id}")]

        public async Task<IActionResult>UpdatBook(int id, [FromBody] Book book)
        {
            if (id != book.Id)
            {
                return BadRequest(new { error = "Bad Request", message = "ID in URL does not match ID in body" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingBook = await _context.books.FindAsync(id);
            if (existingBook == null)
            {
                return NotFound(new { error = "Not Found", message = $"Book with id {id} not found" });
            }
            existingBook.Title = book.Title;
            existingBook.PublishedYear = book.PublishedYear;
            await _context.SaveChangesAsync();
            return Ok(book);
        }
   

    // DELETE /books/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook([FromRoute] int id)
        {
            var book = await _context.books.FindAsync(id);
            if (book == null)
            {
                return NotFound(new { error = "Not Found", message = $"Book with id {id} not found" });
            }
            _context.books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok(new {message="Book deleted successfully!"});
        }

    }
}
