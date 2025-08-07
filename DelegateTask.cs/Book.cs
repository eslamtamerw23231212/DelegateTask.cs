using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateTask.cs
{
    internal class Book
    {
        public delegate void BookDelegate<T>(T B);
        public string ? ISBN { get; set; }
        public string? Title { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        public Book(string _ISBN,string _Title,string[] _Authors,DateTime _PublicationDate,decimal _Price)
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            throw new NotImplementedException();
        }
        

    }
}
