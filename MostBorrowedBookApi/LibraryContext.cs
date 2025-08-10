using Microsoft.EntityFrameworkCore;
using MostBorrowedBookApi.Models;
using System;

namespace MostBorrowedBookApi
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Borrow> Borrows => Set<Borrow>();



        public void Seed()
        {
            if (Books.Any()) return;
            var random = new Random();
            var books = new List<Book>();
            for (int i = 1; i <= 2000; i++)
            {
                books.Add(new Book
                {
                    Id = i,
                    Title = $"Book {i}",
                    Author = $"Author {random.Next(1, 101)}"
                });
            }
            Books.AddRange(books);
            SaveChanges();

            var borrows = new List<Borrow>();
            for (int i = 0; i < 5000; i++)
            {
                borrows.Add(new Borrow
                {
                    BookId = random.Next(1, 2001)
                });
            }
            Borrows.AddRange(borrows);
            SaveChanges();
        }
    }
}
