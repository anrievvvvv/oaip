using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp3
{
    public static class BookStorage
    {
        private static FileManager fileManager = new FileManager();

        public static List<Book> Books { get; private set; }

        static BookStorage()
        {
            LoadFromFile();
        }

        public static void LoadFromFile()
        {
            List<Book> booksFromFile = fileManager.LoadBooks();

            if (booksFromFile.Count > 0)
            {
                Books = booksFromFile;
            }
            else
            {
                Books = new List<Book>
                {
                    new Book { Title = "Война и мир", Author = "Л.Н. Толстой", Year = 1869, Count = 5 },
                    new Book { Title = "Преступление и наказание", Author = "Ф.М. Достоевский", Year = 1866, Count = 3 },
                    new Book { Title = "Мастер и Маргарита", Author = "М.А. Булгаков", Year = 1967, Count = 7 }
                };
                SaveToFile();
            }
        }

        public static void SaveToFile()
        {
            fileManager.SaveBooks(Books);
        }

        public static void AddBook(Book book)
        {
            Books.Add(book);
            SaveToFile();
        }

        public static void UpdateBook(Book targetBook, string title, string author, int year, int count)
        {
            targetBook.Title = title;
            targetBook.Author = author;
            targetBook.Year = year;
            targetBook.Count = count;
            SaveToFile();
        }
    }
}
