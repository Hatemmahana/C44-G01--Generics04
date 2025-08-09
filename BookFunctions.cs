using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics04
{
    public static class BookFunctions
    {
        public static String GetTitle(Book b)
        {
            return b.Title;
        }

        public static String GetAuthors(Book b)
        {
            return string.Join(", ", b.Author);
        }

        public static string GetPrice(Book b)
        {
            return b.Price.ToString();
        }

    }
}