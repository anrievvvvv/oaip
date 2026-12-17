using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public class Task2
    {
        public static void Run()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Console.Write("Введите имя csv-файла (например, table.csv): ");
            string filePath = Console.ReadLine();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            Console.WriteLine("\nСодержимое таблицы:\n");

            using (StreamReader reader = new StreamReader(filePath, Encoding.GetEncoding(1251)))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] columns = line.Split(';');
                    foreach (string col in columns)
                    {
                        Console.Write($"{col,-18}");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
