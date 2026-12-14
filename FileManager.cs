using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WpfApp3
{
    public class FileManager
    {
        private readonly string filePath = "books.txt";
        public void SaveBooks(List<Book> books)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (Book book in books)
                {
                    writer.WriteLine($"{book.Title}|{book.Author}|{book.Year}|{book.Count}");
                }
            }
        }
        public List<Book> LoadBooks()
        {
            List<Book> loadedBooks = new List<Book>();

            if (!File.Exists(filePath))
            {
                return loadedBooks;
            }

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 4 &&
                        int.TryParse(parts[2], out int year) &&
                        int.TryParse(parts[3], out int count))
                    {
                        loadedBooks.Add(new Book
                        {
                            Title = parts[0],
                            Author = parts[1],
                            Year = year,
                            Count = count
                        });
                    }
                }
            }

            return loadedBooks;
        }
    }
}