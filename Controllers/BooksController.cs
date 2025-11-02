using BookStoreApi.Models;
using BookStoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _service;
        private readonly ILogger<BooksController> _logger;

        public BooksController(BookService service, ILogger<BooksController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // LINQ based endpoints
        [HttpGet("by-publisher")]
        public async Task<IActionResult> GetByPublisher()
        {
            var books = await _service.GetBooksSortedByPublisherAsync();
            return Ok(books);
        }

        [HttpGet("by-author")]
        public async Task<IActionResult> GetByAuthor()
        {
            var books = await _service.GetBooksSortedByAuthorAsync();
            return Ok(books);
        }

        // Stored-proc based endpoints
        [HttpGet("by-publisher/sp")]
        public async Task<IActionResult> GetByPublisherSp()
        {
            var books = await _service.GetBooksSortedByPublisherUsingSpAsync();
            return Ok(books);
        }

        [HttpGet("by-author/sp")]
        public async Task<IActionResult> GetByAuthorSp()
        {
            var books = await _service.GetBooksSortedByAuthorUsingSpAsync();
            return Ok(books);
        }

        [HttpGet("total-price")]
        public async Task<IActionResult> GetTotalPrice()
        {
            var total = await _service.GetTotalPriceAsync();
            return Ok(new { totalPrice = total });
        }

        [HttpPost("bulk-insert")]
        public async Task<IActionResult> BulkInsert([FromBody] IEnumerable<Book> books)
        {
            if (books == null || !books.Any())
                return BadRequest(new { message = "No books provided" });

            await _service.AddBooksAsync(books);
            return Ok(new { message = $"{books.Count()} books added successfully." });
        }
    }
}
