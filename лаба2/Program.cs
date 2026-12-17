using System;
using System.Text;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Работа с CSV-файлами ===");
                Console.WriteLine("1. Запись контактов в CSV");
                Console.WriteLine("2. Вывод таблицы из CSV на консоль");
                Console.WriteLine("3. Изменение разделителя и кодировки CSV");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите программу: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Task1.Run();
                        break;
                    case "2":
                        Task2.Run();
                        break;
                    case "3":
                        Task3.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }
}
