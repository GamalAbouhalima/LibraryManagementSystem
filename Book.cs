using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
    public class Book(string title, string author, string iSBN, bool availability = true)
    {
        string title = title;
        string author = author;
        string ISBN = iSBN;
        bool availability = availability;

        public String GetTitle() => this.title;
        public String GetAuthor() => this.author;
        public String GetISBN() => this.ISBN;
        public bool GetAvailability() => availability;

        public void SetAvailability(Boolean v)
        {
            this.availability = v;
        }
    }
}