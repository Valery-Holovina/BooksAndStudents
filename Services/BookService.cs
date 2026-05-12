
using Microsoft.EntityFrameworkCore;

namespace di_app.Services
{
    public interface IBookService
    {
        //CRUD
        public IEnumerable<Book> GetBooks();
        public Book? GetBookById(int id);
        public Book? AddBook(Book book);
        public Book? EditBook(int id, Book book);
        public Book? DeleteBook(int id);
    }

    public class BookService : IBookService
    {
        private readonly BooksContext _context;

        public BookService(BooksContext context)
        {
            _context = context;
        }

        // GET ALL
        public IEnumerable<Book> GetBooks()
        {
            return _context.Book.ToList();
        }

        // GET BY ID
        public Book? GetBookById(int id)
        {
            return _context.Book.FirstOrDefault(x => x.Id == id);
        }

        // CREATE
        public Book? AddBook(Book book)
        {
            if (book == null)
            {
                return null;
            }

            _context.Book.Add(book);
            _context.SaveChanges();

            return book;
        }

        // UPDATE
        public Book? EditBook(int id, Book book)
        {
            Book? oldBook = _context.Book.FirstOrDefault(x => x.Id == id);

            if (oldBook == null)
            {
                return null;
            }

            oldBook.Title = book.Title;
            oldBook.Author = book.Author;
            oldBook.Price = book.Price;

            _context.SaveChanges();

            return oldBook;
        }

        // DELETE
        public Book? DeleteBook(int id)
        {
            Book? book = _context.Book.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return null;
            }

            _context.Book.Remove(book);
            _context.SaveChanges();

            return book;
        }
    }
}

 