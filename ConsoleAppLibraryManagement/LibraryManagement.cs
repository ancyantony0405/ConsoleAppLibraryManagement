using ConsoleAppLibraryManagement.Model;
using ConsoleAppLibraryManagement.Service;
using ConsoleAppLibraryManagement.Utility;

namespace ConsoleAppLibraryManagement
{
    public class LibraryManagement
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("--- College Library Management System ---");
                Console.WriteLine();
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Remove Book");
                Console.WriteLine("3. Display All Books");
                Console.WriteLine("4. Edit Book");
                Console.WriteLine("5. Search by Author");
                Console.WriteLine("6. Search by Title");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                try
                {
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        // Add a Book
                        case 1:
                            // book details - title, author and published date
                            Console.Write("Enter Title: ");
                            string title = Console.ReadLine();
                            if (!Validation.IsValidText(title))
                            {
                                throw new Exception("Invalid title!");
                            }

                            Console.Write("Enter Author: ");
                            string author = Console.ReadLine();
                            if (!Validation.IsValidText(author))
                            {
                                throw new Exception("Invalid author!");
                            }
                            Console.Write("Enter Published Date (yyyy-MM-dd): ");
                            DateTime date = DateTime.Parse(Console.ReadLine());

                            library.AddBook(new Book
                            {
                                Title = title,
                                Author = author,
                                PublishedDate = date
                            });
                            break;

                        // Remove a book
                        case 2:
                            Console.Write("Enter ISBN to remove: ");
                            string removeIsbn = Console.ReadLine();
                            library.RemoveBook(removeIsbn);
                            break;
                        
                        // Display all the available books
                        case 3:
                            library.DisplayAllBooks();
                            break;

                        // Edit book detail
                        case 4:
                            Console.Write("Enter ISBN to edit: ");
                            string editIsbn = Console.ReadLine();
                            Console.Write("Enter new Title: ");
                            string newTitle = Console.ReadLine();
                            Console.Write("Enter new Author: ");
                            string newAuthor = Console.ReadLine();
                            Console.Write("Enter new Published Date (yyyy-MM-dd): ");
                            DateTime newDate = DateTime.Parse(Console.ReadLine());

                            library.EditBook(editIsbn, newTitle, newAuthor, newDate);
                            break;

                        // Search by author
                        case 5:
                            Console.Write("Enter Author name: ");
                            string searchAuthor = Console.ReadLine();
                            var booksByAuthor = library.SearchByAuthor(searchAuthor);
                            foreach (var b in booksByAuthor) 
                                Console.WriteLine(b);
                            break;

                        // Search by title
                        case 6:
                            Console.Write("Enter Title name : ");
                            string searchTitle = Console.ReadLine();
                            var booksByTitle = library.SearchByTitle(searchTitle);
                            foreach (var b in booksByTitle) 
                                Console.WriteLine(b);
                            break;

                        // Exit
                        case 7:
                            exit = true;
                            break;

                        default:
                            Console.WriteLine("Invalid choice! Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key to continue..");
            Console.ReadKey();
        }
    }
}