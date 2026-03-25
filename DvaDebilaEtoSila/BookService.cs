using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvaDebilaEtoSila
{
    internal class BookService
    {
        private readonly LibraryDbContext _db;
        public BookService(LibraryDbContext db)
        {
            _db = db;
        }
        public void AddBook(Book book)
        {
            _db.Books.Add(book);
        }
        public List<Book> GetAllBooks()
        {
            return _db.Books.ToList();
        }
        public void SaveChanges()
        {
            _db.SaveChanges();
        }
        public Book GetBookWithUsers(int bookId)
        {
            return _db.Books
                .Include(b => b.Users) // Подгружаем книги
                .FirstOrDefault(b => b.Id == bookId);
        }
    }
}
