using BookStoreApi.Models;
using BookStoreApi.Repositories;

namespace BookStoreApi.Services
{
    public class BookService
    {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo) { _repo = repo; }

        public Task<IEnumerable<Book>> GetBooksSortedByPublisherAsync() => _repo.GetBooksSortedByPublisherAsync();
        public Task<IEnumerable<Book>> GetBooksSortedByAuthorAsync() => _repo.GetBooksSortedByAuthorAsync();

        public Task<IEnumerable<Book>> GetBooksSortedByPublisherUsingSpAsync() => _repo.GetBooksSortedByPublisherUsingSpAsync();
        public Task<IEnumerable<Book>> GetBooksSortedByAuthorUsingSpAsync() => _repo.GetBooksSortedByAuthorUsingSpAsync();

        public Task<decimal> GetTotalPriceAsync() => _repo.GetTotalPriceAsync();
        public Task AddBooksAsync(IEnumerable<Book> books) => _repo.AddBooksAsync(books);
    }
}
