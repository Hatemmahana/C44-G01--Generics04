using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics04
{
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> books, BookDelegate bookDelegate)
        {

            foreach (Book b in books)
            {
                if (b != null)
                {
                    string result = bookDelegate(b);
                    Console.Write($"{result} ");
                }

            }
        }
    }
}