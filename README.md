# BookStoreApi

.NET 6 Web API that stores Books using EF Core and SQL Server.

## Features
- Get books sorted by Publisher → Author → Title
- Get books sorted by Author → Title
- Stored-proc versions of the above (sp_GetBooksByPublisherAuthorTitle, sp_GetBooksByAuthorTitle)
- Get total price of all books
- Bulk insert books in one DB call
- MLA and Chicago citation computed properties

## How to run
1. Update `appsettings.json` connection string (DefaultConnection).
2. Run migrations:
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
3. Create stored procedures by running `sql/CreateStoredProcs.sql` against the database.
4. Run the API:
   - `dotnet run`
5. Open Swagger at `https://localhost:{port}/swagger` to test endpoints.

## Important files
- `Models/Book.cs` — entity + citation properties
- `Data/BookDbContext.cs` — EF DbContext and seed data
- `Repositories/BookRepository.cs` — all DB access (LINQ + SP)
- `Controllers/BooksController.cs` — API endpoints

## Notes
- EF Core only (no Dapper).
- For large inserts, consider batch size or using `SqlBulkCopy` if extreme performance required.
