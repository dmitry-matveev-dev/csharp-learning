using System;

namespace Library
{
    class Program
    {
        static string[] books = [ "Narnia", "Game of Thrones", "Hobbit" ];
        static void ShowMenu()
        {
            Console.WriteLine("\n=== LIBRARY ===\n1. Show all books\n2. Add book(s)\n3. Remove book\n4. Find book\n5. Sort A-Z\n6. Reverse order\n0. Exit\n");
        }
        static int ChooseOperation()
        {
            Console.Write("Choose the number of operation: ");
            int operation;
            while (!int.TryParse(Console.ReadLine(), out operation))
            {
                Console.Write("Incorrect operation, try again: ");
            }
            return operation;
        }
        static void ShowBooks()
        {
            Console.WriteLine("\n=== YOUR LIBRARY ===");
            if (books.Length == 0)
            {
                Console.WriteLine("No books in library!");
            }
            else
            {
               for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i]}");
                }
            }
        }
        static string GetBook()
        {
            string book;
            Console.Write("\nEnter the name of book or books(for Add) from ', ': ");
            book = Console.ReadLine();
            while ((book == "") || (book == null))
            {
                Console.Write("You dont enter the book, try again: ");
                book = Console.ReadLine();
            }
            return book;
        }
        static void AddBook(string book)
        {
            string[] addBook = book.Split(",", StringSplitOptions.RemoveEmptyEntries);
            int oldLength = books.Length;
            int length = addBook.Length;
            Array.Resize(ref books, oldLength + length);

            for (int i = 0; i < length; i++)
            {
                books[oldLength + i] = addBook[i];
            }

            Console.WriteLine($"Books: {book} in your library!");
        }
        static void RemoveBook(string book)
        {
            int index = Array.IndexOf(books, book);
            if (index < 0)
            {
                Console.WriteLine("Book not found!");
            }
            else
            {
                for (int i = index; i < books.Length - 1; i++)
                {
                    books[i] = books[i + 1];
                }
                Array.Resize(ref books, books.Length - 1);
                Console.WriteLine($"The book {book} is deleted!");
            }
        }
        static void FindBook(string book)
        {
            int index = Array.IndexOf(books, book);
            if (index < 0)
            {
                Console.WriteLine("Book not found!");
            }
            else
            {
                Console.WriteLine($"Found: {books[index]}, index: {index + 1}.");
            }
        }
        static void SortMass()
        {
            Array.Sort(books);
            Console.WriteLine("\nYour library is sorted!");
        }
        static void ReverseMass()
        {
            Array.Reverse(books);
            Console.WriteLine("Your library is reversed!");
        }
        static void Main()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                int operation = ChooseOperation();

                switch (operation)
                {
                    case 1:
                        {
                            ShowBooks();
                            break;
                        }
                    case 2:
                        {
                            string book = GetBook();
                            AddBook(book);
                            break;
                        }
                    case 3:
                        {
                            string book = GetBook();
                            RemoveBook(book);
                            break;
                        }
                    case 4:
                        {
                            string book = GetBook();
                            FindBook(book);
                            break;
                        }
                    case 5:
                        {
                            SortMass();
                            break;
                        }
                    case 6:
                        {
                            ReverseMass();
                            break;
                        }
                    case 0:
                        {
                            Console.WriteLine("\nGoodBye, have a nice day!");
                            isRunning = false;
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("\nYou choose incorrect number of operation, try again!");
                            break;
                        }
                }
            }
        }
    }
}