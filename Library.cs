using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
    public class Library
    {
        List<Book> books = [];

        public void ShowBooks()
        {
            for (int i = 0; i < books.Count; i++)
            {
                Book b = books[i]; // create new instance from book to print all data for books
                Console.WriteLine("Title: " + b.GetTitle());
                Console.WriteLine("Author: " + b.GetAuthor());
                Console.WriteLine("ISBN: " + b.GetISBN());
                Console.WriteLine("Available: " + (b.GetAvailability()));
                Console.WriteLine("---------------------------");
            }
        }


        public void AddBook(Book book)
        {
            books.Add(book);
        }
        public void SearchBook(string title)
        {
            bool isFound = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetTitle() == title)
                {
                    isFound = true;
                    Console.WriteLine($"{books[i].GetTitle()} is in Library");
                    break; 
                }
            }

            if (!isFound)
                Console.WriteLine($"{title} is not in Library");
        }

        public void BorrowBook(string title)
        {
            bool isFound = false;

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetTitle() == title)
                {
                    isFound = true;
                    if (books[i].GetAvailability()) 
                    {
                        books[i].SetAvailability(false); 
                        Console.WriteLine($"You borrowed: {books[i].GetTitle()}");
                    }
                    else
                    {
                        Console.WriteLine($"{books[i].GetTitle()} is already borrowed.");
                    }
                    break;
                }
            }

            if (!isFound)
                Console.WriteLine($"{title} is not in Library");
        }

        public void ReturnBook(string title)
        {
            bool isFound = false;

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetTitle() == title)
                {
                    isFound = true;
                    if (!books[i].GetAvailability())
                    {
                        books[i].SetAvailability(true);
                        Console.WriteLine($"You returned: {books[i].GetTitle()}");
                    }
                    else
                    {
                        Console.WriteLine($"{books[i].GetTitle()} was not borrowed.");
                    }
                    break;
                }
            }

            if (!isFound)
                Console.WriteLine($"{title} is not in Library");
        }

    }

}
