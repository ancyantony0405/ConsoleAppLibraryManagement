using ConsoleAppLibraryManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagement.Service
{
    // Define library operation
    public interface ILibrary
    {
        void AddBook(Book book); 
        void RemoveBook(string isbn);
        void DisplayAllBooks();
        void EditBook(string isbn, string newTitle, string newAuthor, DateTime newPublishedDate);
        List<Book> SearchByAuthor(string author);
        List<Book> SearchByTitle(string title);
    }
}
