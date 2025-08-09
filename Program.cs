using System.Collections.Generic;


namespace Generics04
{
    public delegate string BookDelegate(Book book);

    internal class Program
    {
        static void Main(string[] args)

        {

            List<Book> books = new List<Book>();
            books.Add(new Book("C# Basics", new string[] { "Ahmed", "Omar" }, "111", new DateTime(2020, 5, 1), 100));
            books.Add(new Book("Programming", new string[] { "Hamza", "Hatem" }, "222", new DateTime(2020, 5, 2), 200));
            books.Add(new Book("Algorithms", new string[] { "Amo", "Abo" }, "333", new DateTime(2020, 5, 3), 300));
            books.Add(new Book(".Net", new string[] { "Amad", "marad" }, "444", new DateTime(2020, 5, 4), 400));

            #region User-Defined Delegate

            //Console.Write("The Titles : ");
            //LibraryEngine.ProcessBooks(books,BookFunctions.GetTitle);


            //Console.Write("\n\nThe Prices : ");
            //LibraryEngine.ProcessBooks(books,BookFunctions.GetPrice);


            //Console.Write("\n\nThe Authors : ");
            //LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

            #endregion

            #region Built-in Delegate
            // Func<Book, string> func = BookFunctions.GetTitle;
            //string res = func.Invoke(".Net");

            #endregion

            //Func<Book, string> func = delegate (Book b) { return b.ISBN??"-1"; };
            //Book myBook = new Book { ISBN= "111" };
            //string res = func.Invoke(myBook);

            #region Enomyous Method  

           // LibraryEngine.ProcessBooks(books, delegate (Book book) { return book.ISBN; });
            #endregion

            #region Lambada Method  

            //LibraryEngine.ProcessBooks(books,(Book) => Book.PublicationDate.ToString() ?? "2000" );
            #endregion








        }


    }

}