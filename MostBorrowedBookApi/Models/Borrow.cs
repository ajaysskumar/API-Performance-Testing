namespace MostBorrowedBookApi.Models
{
    public class Borrow
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
    }
}
