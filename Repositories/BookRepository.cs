using BookStoreApi.Data;
using BookStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookDbContext _context;

        public BookRepository(BookDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetBooksSortedByPublisherAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(b => b.Publisher)
                .ThenBy(b => b.AuthorLastName)
                .ThenBy(b => b.AuthorFirstName)
                .ThenBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooksSortedByAuthorAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(b => b.AuthorLastName)
                .ThenBy(b => b.AuthorFirstName)
                .ThenBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooksSortedByPublisherUsingSpAsync()
        {
            return await _context.Books
                .FromSqlRaw("EXEC sp_GetBooksByPublisherAuthorTitle")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooksSortedByAuthorUsingSpAsync()
        {
            return await _context.Books
                .FromSqlRaw("EXEC sp_GetBooksByAuthorTitle")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPriceAsync()
        {
            return await _context.Books.SumAsync(b => b.Price);
        }

        public async Task AddBooksAsync(IEnumerable<Book> books)
        {
            if (books == null) return;

            await _context.Books.AddRangeAsync(books);
            await _context.SaveChangesAsync();
        }
    }
}
