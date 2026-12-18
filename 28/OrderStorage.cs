using System;
using System.Collections.Generic;

namespace WpfApp3
{
    public static class OrderStorage
    {
        private static FileManager fileManager = new FileManager();

        public static List<Order> Orders { get; private set; }

        static OrderStorage()
        {
            LoadFromFile();
        }

        public static void LoadFromFile()
        {
            Orders = fileManager.LoadOrders();
        }

        public static void SaveToFile()
        {
            fileManager.SaveOrders(Orders);
        }

        public static void CreateOrder(Client client, Book book)
        {
            var order = new Order
            {
                Id = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                ClientLogin = client.Login,
                ClientFullName = client.FullName,
                CardNumber = client.CardNumber,
                BookTitle = book.Title,
                BookAuthor = book.Author,
                OrderDate = DateTime.Now
            };

            Orders.Add(order);
            SaveToFile();
        }

        public static void CancelOrder(Order order)
        {
            if (order == null) return;

            Orders.Remove(order);
            SaveToFile();

            // Возвращаем экземпляр книги в библиотеку (+1)
            BookStorage.ReturnBookByTitle(order.BookTitle, order.BookAuthor);
        }
    }
}
