using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvaDebilaEtoSila
{
    internal static class Service
    {
        private static LibraryDbContext context = new LibraryDbContext();
        public static UserService User()
        {
            UserService userService = new UserService(context);
            return userService;
        }

        public static BookService Book()
        {
            BookService bookService = new BookService(context);
            return bookService;
        }

        
    }
}
