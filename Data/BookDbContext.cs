using BookStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Data
{
    public class BookDbContext : DbContext
    {
       public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().ToTable("Books");

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Publisher = "O'Reilly", Title = "Learning C#", AuthorFirstName = "John", AuthorLastName = "Smith", Price = 49.99m, PublicationYear = 2022 },
                new Book { Id = 2, Publisher = "Packt", Title = "Mastering EF Core", AuthorFirstName = "Alice", AuthorLastName = "Adams", Price = 59.99m, PublicationYear = 2021 },
                new Book { Id = 3, Publisher = "O'Reilly", Title = "C# in Depth", AuthorFirstName = "John", AuthorLastName = "Smith", Price = 39.99m, PublicationYear = 2020 }
            );

            base.OnModelCreating(modelBuilder);
        }

    }
}
