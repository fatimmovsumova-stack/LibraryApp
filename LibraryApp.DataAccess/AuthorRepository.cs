using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : BaseRepository<Author>
    {
        protected override string TableName
        {
            get { return "Authors"; }
        }

        protected override string IdColumn
        {
            get { return "AuthorId"; }
        }
    }
}
