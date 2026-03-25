using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvaDebilaEtoSila
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Author { get; set; }
        public string Janr { get; set; }

        public int Count { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
       // public string Surname = Name;
    }
}
