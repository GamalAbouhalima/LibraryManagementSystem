namespace Library_Management_System
{
   
   
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

         
            
            // Adding books to the library

            library.AddBook(new Book(title: "The Great Gatsby", author: "F. Scott Fitzgerald", "9780743273565",true));
            library.AddBook(new Book("To Kill a Mockingbird", author: "Harper Lee", "9780061120084",true));
            library.AddBook(new Book("1984", author: "George Orwell", "9780451524935",true));
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("------------ Books Added Successfully -------");
            Console.WriteLine("---------------------------------------------");
            // to Print all Data which Added before
            library.ShowBooks();
            // Searching and borrowing



            Console.WriteLine("Searching books...");
            Console.WriteLine("---------------------------------------------");
            library.SearchBook("1984");
            library.SearchBook("Gravity");
            Console.WriteLine("---------------------------------------------");

            Console.WriteLine("Borrowing books...");
            Console.WriteLine("---------------------------------------------");
            
            library.BorrowBook("The Great Gatsby");
            library.BorrowBook("1984");
            library.BorrowBook("Harry Potter"); // This book is not in the library 


            // to check avilability of books changed or not after Borrowing
            Console.WriteLine("**********************************************");
            library.ShowBooks();
            Console.WriteLine("**********************************************");

            //// Returning books

            Console.WriteLine("\nReturning books...");
            Console.WriteLine("---------------------------------------------");

            library.ReturnBook("The Great Gatsby");
            library.ReturnBook("Harry Potter"); // This book is not borrowed
                                                // to check avilability of books changed or not after Returning
            Console.WriteLine("**********************************************");
            library.ShowBooks();
            Console.WriteLine("**********************************************");

            Console.ReadLine();
        }
    }
}
