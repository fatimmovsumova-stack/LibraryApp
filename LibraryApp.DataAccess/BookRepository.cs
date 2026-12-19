using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : BaseRepository<Book>
    {
        protected override string TableName
        {
            get { return "Books"; }
        }

        protected override string IdColumn
        {
            get { return "BookId"; }
        }
    }
}
