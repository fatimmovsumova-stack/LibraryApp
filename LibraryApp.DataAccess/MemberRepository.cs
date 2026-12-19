using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : BaseRepository<Member>
    {
        protected override string TableName
        {
            get { return "Members"; }
        }

        protected override string IdColumn
        {
            get { return "MemberId"; }
        }
    }
}
