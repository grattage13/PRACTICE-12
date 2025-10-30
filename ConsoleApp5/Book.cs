using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Book
    {
        private readonly string isbn;
        public string title { get; set; }
        public string author { get; set; }

        public Book(string bookIsbn, string Title, string Author)
        {
            isbn = bookIsbn;
            title = Title;
            author = Author;
        }

        public void infoToShow()
        {
            Console.WriteLine($"ISBN: {isbn}");
            Console.WriteLine($"Название книги: {title}");
            Console.WriteLine($"Автор: {author}");
        }


    }
}
