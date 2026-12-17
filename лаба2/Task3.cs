using System;
using System.IO;
using System.Text;

namespace ConsoleApp11
{
    public class Task3
    {
        public static void Run()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Console.Write("Введите имя исходного csv-файла: ");
            string sourcePath = Console.ReadLine();

            if (!File.Exists(sourcePath))
            {
                Console.WriteLine("Исходный файл не найден.");
                return;
            }

            Console.Write("Введите новую кодировку (например, utf-8, windows-1251, ascii): ");
            string encodingName = Console.ReadLine();

            Encoding targetEncoding;
            try
            {
                targetEncoding = Encoding.GetEncoding(encodingName);
            }
            catch
            {
                Console.WriteLine("Неизвестная кодировка. Будет использована UTF-8.");
                targetEncoding = Encoding.UTF8;
            }

            Console.Write("Введите новый разделитель (например, , или | или \\t): ");
            string newSeparator = Console.ReadLine();
            if (newSeparator == "\\t") newSeparator = "\t";

            Console.Write("Введите имя нового файла: ");
            string targetPath = Console.ReadLine();

            string content = File.ReadAllText(sourcePath, Encoding.UTF8);

            char oldSeparator = content.Contains(';') ? ';' : ',';
            string updatedContent = content.Replace(oldSeparator.ToString(), newSeparator);

            File.WriteAllText(targetPath, updatedContent, targetEncoding);

            Console.WriteLine($"\nФайл успешно переписан в {targetPath} с кодировкой {targetEncoding.WebName}.");
        }
    }
}
