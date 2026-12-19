
namespace LibraryApp.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int? PublishYear { get; set; }
        public int? PageCount { get; set; }
    }
}
