using BookStoreApi.Models;

namespace BookStoreApi.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetBooksSortedByPublisherAsync();
        Task<IEnumerable<Book>> GetBooksSortedByAuthorAsync();

        Task<IEnumerable<Book>> GetBooksSortedByPublisherUsingSpAsync();
        Task<IEnumerable<Book>> GetBooksSortedByAuthorUsingSpAsync();

        Task<decimal> GetTotalPriceAsync();
        Task AddBooksAsync(IEnumerable<Book> books);
    }
}
