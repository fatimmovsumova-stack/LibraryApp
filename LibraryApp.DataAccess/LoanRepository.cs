using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : BaseRepository<Loan>
    {
        protected override string TableName
        {
            get { return "Loans"; }
        }

        protected override string IdColumn
        {
            get { return "LoanId"; }
        }
    }
}
