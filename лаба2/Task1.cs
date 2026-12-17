using System;
using System.IO;
using System.Text;

namespace ConsoleApp11
{
    public class Task1
    {
        public static void Run()
        {
            Console.Write("Введите количество контактов: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Некорректное число.");
                return;
            }

            string filePath = "contacts.csv";

            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("name;contact");

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\nКонтакт №{i + 1}:");
                    Console.Write("Введите название контакта: ");
                    string name = Console.ReadLine();

                    Console.Write("Введите сам контакт: ");
                    string contact = Console.ReadLine();

                    writer.WriteLine($"{name};{contact}");
                }
            }

            Console.WriteLine($"\nДанные успешно сохранены в файл {filePath}");
        }
    }
}
