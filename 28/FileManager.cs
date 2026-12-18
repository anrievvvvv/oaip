using System;
using System.Collections.Generic;
using System.IO;

namespace WpfApp3
{
    public class FileManager
    {
        private readonly string booksFilePath = "books.txt";
        private readonly string ordersFilePath = "orders.txt";

        public void SaveBooks(List<Book> books)
        {
            using (StreamWriter writer = new StreamWriter(booksFilePath, false))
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

            if (!File.Exists(booksFilePath))
                return loadedBooks;

            using (StreamReader reader = new StreamReader(booksFilePath))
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

        public void SaveOrders(List<Order> orders)
        {
            using (StreamWriter writer = new StreamWriter(ordersFilePath, false))
            {
                foreach (Order order in orders)
                {
                    writer.WriteLine($"{order.Id}|{order.ClientLogin}|{order.ClientFullName}|{order.CardNumber}|{order.BookTitle}|{order.BookAuthor}|{order.OrderDate:O}");
                }
            }
        }

        public List<Order> LoadOrders()
        {
            List<Order> loadedOrders = new List<Order>();

            if (!File.Exists(ordersFilePath))
                return loadedOrders;

            using (StreamReader reader = new StreamReader(ordersFilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 7 && DateTime.TryParse(parts[6], out DateTime date))
                    {
                        loadedOrders.Add(new Order
                        {
                            Id = parts[0],
                            ClientLogin = parts[1],
                            ClientFullName = parts[2],
                            CardNumber = parts[3],
                            BookTitle = parts[4],
                            BookAuthor = parts[5],
                            OrderDate = date
                        });
                    }
                }
            }

            return loadedOrders;
        }
    }
}
