
using System.Collections.Generic;
using LibraryApp.Entities;
using LibraryApp.DataAccess;

namespace LibraryApp.Business
{
    public class LibraryService
    {
        private AuthorRepository authorRepository;
        private BookRepository bookRepository;
        private MemberRepository memberRepository;
        private LoanRepository loanRepository;

        public LibraryService()
        {
            authorRepository = new AuthorRepository();
            bookRepository = new BookRepository();
            memberRepository = new MemberRepository();
            loanRepository = new LoanRepository();
        }

        

        public void AddAuthor(Author author)
        {
            authorRepository.Add(author);
        }

        public List<Author> GetAllAuthors()
        {
            return authorRepository.GetAll();
        }

        

        public void AddBook(Book book)
        {
            bookRepository.Add(book);
        }

        public List<Book> GetAllBooks()
        {
            return bookRepository.GetAll();
        }

        public Book GetBookById(int id)
        {
            return bookRepository.GetById(id);
        }

        public void UpdateBook(Book book)
        {
            bookRepository.Update(book);
        }

        public void DeleteBook(int id)
        {
            bookRepository.Delete(id);
        }

        

        public void AddMember(Member member)
        {
            memberRepository.Add(member);
        }

        public List<Member> GetAllMembers()
        {
            return memberRepository.GetAll();
        }

     

        public void AddLoan(Loan loan)
        {
            loanRepository.Add(loan);
        }

        public List<Loan> GetAllLoans()
        {
            return loanRepository.GetAll();
        }
    }
}
