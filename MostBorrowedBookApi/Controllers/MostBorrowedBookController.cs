using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MostBorrowedBookApi.Models;

namespace MostBorrowedBookApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MostBorrowedBookController : ControllerBase
    {
        private readonly LibraryContext _context;
        public MostBorrowedBookController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _context.Books
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    BorrowCount = b.Borrows.Count
                })
                .OrderByDescending(b => b.BorrowCount)
                .FirstOrDefaultAsync();

            if (result == null || result.BorrowCount == 0)
                return NotFound("No borrow records found.");

            return Ok(result);
        }
    }
}
