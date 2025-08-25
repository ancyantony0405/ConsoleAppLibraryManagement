using ConsoleAppLibraryManagement.Model;
using ConsoleAppLibraryManagement.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagement.Service
{
    public class Library : ILibrary
    {
        private Dictionary<string, Book> books = new Dictionary<string, Book>();

        // Add book with validation and auto-generated ISBN
        public void AddBook(Book book)
        {
            string isbn;
            do
            {
                isbn = Validation.GenerateISBN(); // Auto-generate 5-digit ISBN
            } 
            while (books.ContainsKey(isbn));   // Check for uniqueness

            book.ISBN = isbn;  // Assign unique ISBN
            books[book.ISBN] = book;  // Add book to dictionary

            Console.WriteLine($"Book added successfully!");
            Console.WriteLine($"Generated ISBN: {book.ISBN}");
        }

        // Remove a book by ISBN
        public void RemoveBook(string isbn)
        {
            if (books.Remove(isbn))
                Console.WriteLine("Book removed successfully!");
            else
                Console.WriteLine("Book not found!");
        }

        // Display all books
        public void DisplayAllBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Sorry, currently no book available");
                return;
            }

            Console.WriteLine("--- Library Books ---");
            foreach (var book in books.Values)
            {
                Console.WriteLine(book);
            }
        }

        // Edit Book detail
        public void EditBook(string isbn, string newTitle, string newAuthor, DateTime newPublishedDate)
        {
            if (books.ContainsKey(isbn))
            {
                Book book = books[isbn];

                // Update the details
                book.Title = newTitle;
                book.Author = newAuthor;
                book.PublishedDate = newPublishedDate;

                Console.WriteLine("Book details updated successfully!");
            }
            else
            {
                Console.WriteLine("Error: Book with given ISBN not found!");
            }
        }

        // Search by Author
        public List<Book> SearchByAuthor(string author)
        {
            var result = books.Values
                .Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (result.Count == 0)
                Console.WriteLine("No books found for the given author.");

            return result;
        }

        // Search by Title
        public List<Book> SearchByTitle(string title)
        {
            var result = books.Values
                .Where(b => b.Title.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (result.Count == 0)
                Console.WriteLine("No books found with the given title.");

            return result;
        }

    }
}