namespace MostBorrowedBookApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
    }
}
