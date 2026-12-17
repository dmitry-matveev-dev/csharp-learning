using System;

namespace Library
{
    class Program
    {
        static string[] books = ["Narnia", "Game of Thrones", "Hobbit"];
        static void ShowMenu()
        {
            Console.WriteLine("\n=== LIBRARY ===\n1. Show all books\n2. Add book(s)\n3. Remove book\n4. Find book\n5. Sort A-Z\n6. Reverse order\n0. Exit\n");
        }
        static int ChooseOperation()
        {
            Console.Write("Choose the number of operation: ");
            int operation;
            while (!int.TryParse(Console.ReadLine(), out operation) || !IsValidOperation(operation: operation))
            {
                Console.Write("Incorrect operation, try again: ");
            }
            return operation;
        }
        static bool IsValidOperation(int min = 0, int max = 6, int operation = -1)
        {
            return operation >= min && operation <= max;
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
        static int GetBookIndex(string book)
        {
            return Array.IndexOf(books, book);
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
        static int AddBooks(string book)
        {
            string[] addBook = book.Split(",", StringSplitOptions.RemoveEmptyEntries);
            int oldLength = books.Length;
            int length = addBook.Length;
            Array.Resize(ref books, oldLength + length);

            for (int i = 0; i < length; i++)
            {
                books[oldLength + i] = addBook[i].Trim();
            }

            return length;
        }
        static bool RemoveBook(string book)
        {
            int index = GetBookIndex(book);
            if (index < 0)
            {
                return false;
            }
            else
            {
                for (int i = index; i < books.Length - 1; i++)
                {
                    books[i] = books[i + 1];
                }
                Array.Resize(ref books, books.Length - 1);

                return true;
            }
        }
        static int FindBook(string book)
        {
            int index = GetBookIndex(book);
            if (index < 0)
            {
                return -1;
            }
            else
            {
                return index + 1;
            }
        }
        static void SortBooks(bool descending = false)
        {
            Array.Sort(books);
            if (descending)
            {
                Array.Reverse(books);
            }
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
                            int booksers = AddBooks(book);
                            Console.WriteLine($"The {booksers} books add to your library!");
                            break;
                        }
                    case 3:
                        {
                            string book = GetBook();
                            bool removed = RemoveBook(book);
                            if (!removed)
                            {
                                Console.WriteLine($"The book {book} dont find in your library and dont deleted!");
                            }
                            else
                            {
                                Console.WriteLine($"The book {book} is deleted, your library have {books.Length} book!");
                            }
                            break;
                        }
                    case 4:
                        {
                            string book = GetBook();
                            int indexBook = FindBook(book);
                            if (indexBook < 0)
                            {
                                Console.WriteLine($"No book {book} in your library!");
                            }
                            else
                            {
                                Console.WriteLine($"Your book {book} in {indexBook} place!");
                            }
                            break;
                        }
                    case 5:
                        {
                            SortBooks();
                            Console.WriteLine("\nYour books are sorted!");
                            break;
                        }
                    case 6:
                        {
                            SortBooks(descending: true);
                            Console.WriteLine("\nYour library reversed!");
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