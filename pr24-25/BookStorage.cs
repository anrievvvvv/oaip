using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Text;
using WpfApp3;

namespace WpfApp3
{
    public static class BookStorage
    {
        public static List<Book> Books { get; } = new List<Book>
        {
            new Book { Title = "Война и мир", Author = "Л.Н. Толстой", Year = 1869, Count = 5 },
            new Book { Title = "Преступление и наказание", Author = "Ф.М. Достоевский", Year = 1866, Count = 3 },
            new Book { Title = "Мастер и Маргарита", Author = "М.А. Булгаков", Year = 1967, Count = 7 }
        };

        public static void AddBook(Book book)
        {
            Books.Add(book);
        }

        public static void UpdateBook(Book targetBook, string title, string author, int year, int count)
        {
            targetBook.Title = title;
            targetBook.Author = author;
            targetBook.Year = year;
            targetBook.Count = count;
        }
    }
}
