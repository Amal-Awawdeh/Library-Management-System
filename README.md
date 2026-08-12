# Library Management System

## Description
A simple C# console application for managing a library system.

## Features 
1. Add books
2. View books with details
3. Search for a book by ID or title
4. Borrow a book
5. Return a book and calculate the duration it was borrowed
6. Delete a book
7. Save books to a file
8. Load books from a file
9. Generate a report about the library

## C# Concepts Implemented
- Classes and Objects: Used the `Book` class to represent books and create book objects.
- `switch/case`: Used to handle the user's menu selection.
- Random: Used to generate unique 7-digit book IDs.
- `List<Book>`: Used to store books in memory.
- `foreach`: Used to iterate through books when displaying and processing them.
- DateTime and TimeSpan: Used to manage publication and borrowing dates and calculate the borrowing duration.
- File Handling: Used `File` from `System.IO` to save and load books from `books.txt`.
- StringBuilder: Used in `SaveBooks()` to build the book data before saving it to the file.
- LINQ: Used with `Where` for searching and with `Count`, `Min`, and `Max` for generating the report.
- Delegates and Events: Used `BookEventHandler` and `StatusChanged` to display messages when a book is borrowed or returned.
- Async/Await: Used in the `SaveBooks()` and `LoadBooks()` methods for asynchronous file operations.
- Exception Handling : Used with `try/catch/finally in IO operation / Load and save.

## Technologies
- C#
- .NET
- Visual Studio 2026 (IDE)

## How to Run
1. Clone the repository.
2. Open the project in Visual Studio and run it.


