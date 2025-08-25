using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagement.Model
{
    public class Book
    {   
        // Fields
        public string ISBN { get; set; } // Auto-generated unique 5-digit ISBN
        public string Title { get; set; } // Title
        public string Author { get; set; } // Author
        public DateTime PublishedDate { get; set; } // Published date

        // Default constructor
        public Book()
        {
            
        }

        // Parametrized constructor
        public Book(string title, string author, DateTime publishedDate)
        {
            Title = title;
            Author = author;
            PublishedDate = publishedDate;
            // ISBN will be generated when the book is added to the library
        }

        // Tostring() method
        public override string ToString()
        {
            return $"ISBN : {ISBN} | Title : {Title} | Author : {Author} | PublishedDate : {PublishedDate:yyyy-MM-dd}";
        }
    }
}
