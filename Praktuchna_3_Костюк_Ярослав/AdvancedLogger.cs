using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Praktuchna_3
{
    public class AdvancedLogger
    {
        private StringBuilder _logBuilder = new StringBuilder();

        private List<string> _logEntries = new List<string>();

        //  Додавання логу
        public void Log(string level, string message)
        {
          
            string entry = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] [{level}] {message}";

            _logBuilder.AppendLine(entry);
            _logEntries.Add(entry);
        }

        // Збереження у файл
        public void SaveToFile(string path)
        {
            try
            {
                File.WriteAllText(path, _logBuilder.ToString());
                Console.WriteLine($"Логи успішно збережено у файл: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при збереженні файлу: {ex.Message}");
            }
        }

        //  Отримання логів за певним рівнем 
        public string GetLogsByLevel(string level)
        {
            StringBuilder result = new StringBuilder();

            foreach (string entry in _logEntries)
            {
                if (entry.Contains($"[{level}]"))
                {
                    result.AppendLine(entry);
                }
            }

            if (result.Length == 0)
            {
                return $"Логів з рівнем [{level}] не знайдено.";
            }

            return result.ToString();
        }

        //  Очищення логів
        public void Clear()
        {
            _logBuilder.Clear();
            _logEntries.Clear();
            Console.WriteLine("Логи очищено.");
        }

        //  Отримання заданої кількості останніх записів
        public string GetLast(int count)
        {
            if (_logEntries.Count == 0)
            {
                return "Логів немає.";
            }

            StringBuilder result = new StringBuilder();

            // Визначаємо, звідки починати цикл, щоб не вийти за межі списку
            int start = _logEntries.Count - count;
            if (start < 0)
            {
                start = 0;
            }

            for (int i = start; i < _logEntries.Count; i++)
            {
                result.AppendLine(_logEntries[i]);
            }

            return result.ToString();
        }
    }
}
