# Most Borrowed Book API

A simple ASP.NET Core Web API with an in-memory database. It exposes a single endpoint `/mostborrowedbook` that returns the book with the highest borrow count. The database is seeded with thousands of book and borrow records at startup (no external seeding libraries used).

## How to Run

1. Navigate to the project directory:
   ```sh
   cd MostBorrowedBookApi
   ```
2. Run the API:
   ```sh
   dotnet run
   ```
3. Access the endpoint:
   - [http://localhost:5127/mostborrowedbook](http://localhost:5127/mostborrowedbook)
   - Or use Swagger UI at [http://localhost:5127/swagger](http://localhost:5127/swagger)

## Endpoint
- `GET /mostborrowedbook`: Returns the book with the highest borrow count.

## Notes
- Uses in-memory database, so data resets on restart.
- No unit tests included.
- No external libraries used for seeding data.
