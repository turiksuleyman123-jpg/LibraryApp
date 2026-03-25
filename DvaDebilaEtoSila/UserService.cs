using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvaDebilaEtoSila
{
    internal class UserService
    {
        private readonly LibraryDbContext _db;
        public UserService(LibraryDbContext db)
        {
            _db = db;
        }
        public void AddUser(User book)
        {
            
            _db.Users.Add(book);
        }
        public List<User> GetAllUsers()
        {
            return _db.Users.ToList();
        }
        public void RemoveUser(User user)
        {
            _db.Users.Remove(user);
        }
        public void SaveChanges()
        {
            _db.SaveChanges();
        }
        /*public void UpdateUser(User user)
        {
            _db.Users.Update(user);
        }*/
        public User GetUserWithBooks(int userId)
        {
            return _db.Users
                .Include(u => u.Books) // Подгружаем книги
                .FirstOrDefault(u => u.Id == userId);
        }
        public static User? GetById(List<User> users, int id)
        {
            foreach (User i in users)
            {
                if (i.Id == id) return i;
            }
            return null;
        }

    }
}
