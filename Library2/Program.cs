using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using static Library.Program;

namespace Library
{
    internal class Program
    {
        delegate void BookEventHandler(string message);
        static event BookEventHandler StatusChanged;
        const string filePath = "books.txt";

    /// <summary>
    /// books in the library
    /// </summary>
    public class Book
        {
            public string Id { set; get; }
            private string title;
            private string author;
            public string Category { get; set; }
            public DateTime PublishDate { set; get; }
            public bool IsBorrowed { set; get; }
            public DateTime? BorrowDate { set; get; }
            public string Title
            {
                set
                {
                    if (string.IsNullOrWhiteSpace(value)) // validation the title to avoid null
                        throw new ArgumentException("Title cant be empty!");
                    title = value;
                }
                get { return title; }
            }

            public string Author
            {
                set
                {
                    if (string.IsNullOrWhiteSpace(value)) //// validation the author to avoid null
                        throw new ArgumentException("Author can't be empty!");
                    author = value;
                }
                get { return author; }
            }

            public Book(string title, string id, string author, string category, DateTime publishDate)
            {

                Id = id;
                Title = title;
                Author = author;
                Category = category;
                PublishDate = publishDate;
            }


        }
        static string GenerateID(List<Book> books)
        {
            Random rand = new Random();
            string str = "123456789";
            string id;
            /* Generate a 7-digit ID and make sure
               it does not already exist in the library */
            do
            {
                id = "";

                for (int i = 0; i < 7; i++)
                    id += str[rand.Next(str.Length)];

            } while (books.Any(b => b.Id == id));
            return id;
        }

        /// <summary>
        /// Adds a new book to the library
        /// </summary>
        static void AddBook(List<Book> b)
        {
            Console.WriteLine("Enter Title: ");
            string title = Console.ReadLine();
            Console.WriteLine("Enter Author:");
            string author = Console.ReadLine();
            Console.WriteLine("Enter Category:");
            string category = Console.ReadLine();
            Console.WriteLine("Enter Publish Date: ");
            DateTime publishDate;

            // Validate the publish date.
            while (!DateTime.TryParse(Console.ReadLine(), out publishDate))
            {
                Console.WriteLine("Invalid date! Please enter a valid date:");
            }
            string id = GenerateID(b);
            b.Add(new Book(title, id, author, category, publishDate));
        }

        /// <summary>
        /// View all books in the library with details
        /// </summary>
        static void ViewBooks(IEnumerable<Book> b)
        {
            foreach (Book book in b)
            {
                Console.WriteLine($"Title: {book.Title}\nId: {book.Id}\nAuthor: {book.Author}\nCategory: {book.Category}\n" +
                    $"Publish Date: {book.PublishDate}\nIs Borrowed? {book.IsBorrowed}\nBorrow Date: {book.BorrowDate}");
                Console.WriteLine("**********************************");
            }

        }
        /// <summary>
        /// Searching for a specific book
        /// </summary>
        static IEnumerable<Book> Search(List<Book> b)
        {
            int c;
            bool valid = true;
            IEnumerable<Book> result = null;
            do
            {
                //Defining the search method
                Console.WriteLine("Search By:\n1- ID\n2- Title\nenter your choice:");
                if (!int.TryParse(Console.ReadLine(), out c))
                {
                    Console.WriteLine("Invalid input! Please enter a number:\n");
                    continue;
                }

                switch (c)
                {
                    case 1:
                        Console.WriteLine("Enter Id:");
                        string id = Console.ReadLine();
                        result = b.Where(s => s.Id == id);
                        valid = true;
                        break;
                    case 2:
                        Console.WriteLine("Enter Title:");
                        string title = Console.ReadLine();
                        result = b.Where(s => s.Title.ToLower() == title.ToLower());
                        valid = true;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice! Try Again\n");
                        valid = false;
                        break;
                }

            } while (!valid);
            return result;
        }

        /// <summary>
        /// Borrow book
        /// </summary>
        static void Borrow(List<Book> b)
        {
            Console.WriteLine("Enter book id:");
            string id = Console.ReadLine();
            Book result = b.FirstOrDefault(s => s.Id == id);
            if (result == null)
            {
                Console.WriteLine("Book not found");
                return;
            }
            if (!result.IsBorrowed)
            {
                result.IsBorrowed = true;
                result.BorrowDate = DateTime.Now;
                StatusChanged?.Invoke("Book was borrowed successfully!");
                return;
            }
            Console.WriteLine("Book already borrowed! ");
        }

        /// <summary>
        /// Return Book to the Library
        /// </summary>
        static void Return(List<Book> b)
        {
            Console.WriteLine("Enter book id:");
            string id = Console.ReadLine();
            Book result = b.FirstOrDefault(s => s.Id == id);
            if (result == null)
            {
                Console.WriteLine("Incorrect id!");
                return;
            }
            if (result.IsBorrowed)
            {
                //Total Borrow Days
                TimeSpan totalBorrowDays = DateTime.Now - result.BorrowDate.Value;
                result.IsBorrowed = false;
                result.BorrowDate = null;
                Console.WriteLine($"Total borrow days: {totalBorrowDays.Days}");
                StatusChanged?.Invoke("Book was returned successfully!");
                return;
            }
            Console.WriteLine("Book already returned! ");
        }

        /// <summary>
        /// Remove book from the Library
        /// </summary>
        static void RemoveBook(List<Book> b)
        {
            Console.WriteLine("Enter id:");
            string id = Console.ReadLine();
            //Check whether the book exists.
            Book result = b.FirstOrDefault(s => s.Id == id);
            if (result != null)
            {
                b.Remove(result);
                Console.WriteLine("Book was Deleted");
                return;
            }
            Console.WriteLine("book not found");
        }

        /// <summary>
        /// save books to the file using async/await (non blocking)
        /// </summary>
        static async Task SaveBooks(List<Book> b)
        {
            StringBuilder books = new StringBuilder();
            foreach (Book book in b)
            {
                books.AppendLine($"{book.Id},{book.Title},{book.Author},{book.Category}," +
                              $"{book.PublishDate},{book.IsBorrowed},{book.BorrowDate}");
            }
            //Exception Handling
            try
            {
                await File.WriteAllTextAsync(filePath, books.ToString());
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
            finally { Console.WriteLine("Save operation completed."); }
        }

        /// <summary>
        /// Load books from file to the List<Book> using async/awai (non blocking)
        /// </summary>
        static async Task LoadBooks(List<Book> b)
        {
            // Check whether the file exists.
            if (!File.Exists(filePath))
            {
                Console.WriteLine("file doesnt exist!");
                return;
            }

            /* Clear the current list first,
               then load the books from the file
              to avoid duplicate entries.*/
            b.Clear();

            try
            {
                string[] books = await File.ReadAllLinesAsync(filePath);
                foreach (string s in books)
                {
                    string[] parts = s.Split(',');
                    string id = parts[0];
                    string title = parts[1];
                    string author = parts[2];
                    string category = parts[3];
                    DateTime publischDate;
                    DateTime.TryParse(parts[4], out publischDate);
                    bool isborrowed = bool.Parse(parts[5]);
                    DateTime? borrowDate = null;
                    if (isborrowed && DateTime.TryParse(parts[6], out DateTime parsedDate))
                    {
                        borrowDate = parsedDate;
                    }
                    Book book = new Book(title, id, author, category, publischDate);
                    book.IsBorrowed = isborrowed;
                    book.BorrowDate = borrowDate;
                    b.Add(book);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
            }
            finally { Console.WriteLine("Load operation completed."); }
        }

        /// <summary>
        /// Generates a report about the books
        /// </summary>
        static void GenerateReport(List<Book> b)
        {
            if (!b.Any())  //Check for the presence of elements to avoid exceptions
            {
                Console.WriteLine("No books available to generate a report ");
                return;
            }
            var totalNum = b.Count();
            var CountOfBorrowed = b.Count(s => s.IsBorrowed == true);
            var available = b.Count(s => s.IsBorrowed == false);
            var oldestBook = b.Min(s => s.PublishDate);
            var newestBook = b.Max(s => s.PublishDate);
            string report = $"totalNum: {totalNum}\nCount of borrowed: {CountOfBorrowed}, Available: {available}\n" +
                $"The Oldest book: {oldestBook}\nthe Newest book: {newestBook}";
            Console.WriteLine(report);
            File.WriteAllText("report.txt", report);

        }

        /// <summary>
        /// Displays a message when the book status changes
        /// </summary>
        static void Notify(string message)
        {
            Console.WriteLine(message);
        }

        static async Task Main(string[] args)
        {
            List<Book> books = new List<Book>();
            int choice;
            StatusChanged += Notify;

            do
            {
                Console.WriteLine("1- Add Book\n2- View Books\n3- Search Book\n4- Borrow Book\n" +
                    "5- Return Book\n6- Delete Book\n7- Save Books\n8- Load Books\n" +
                    "9- Generate Report\n10- Exit\nEnter your Choice:");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please Enter a number:\n");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddBook(books);
                        break;
                    case 2:
                        ViewBooks(books);
                        break;
                    case 3:
                        IEnumerable<Book> result = Search(books);
                        if (!result.Any())
                        {
                            Console.WriteLine("Book not found.");
                        }
                        else
                            ViewBooks(result);
                        break;
                    case 4:
                        Borrow(books);
                        break;
                    case 5:
                        Return(books);
                        break;
                    case 6:
                        RemoveBook(books);
                        break;
                    case 7:
                        await SaveBooks(books);
                        break;
                    case 8:
                        await LoadBooks(books);
                        break;
                    case 9:
                        GenerateReport(books);
                        break;
                    case 10:
                        break;
                    default:
                        Console.WriteLine("Invalid Choice! Try Again\n");
                        break;
                }

            } while (choice != 10);

        }
    }

}
