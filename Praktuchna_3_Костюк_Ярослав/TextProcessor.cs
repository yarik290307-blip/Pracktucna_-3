using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics; 

namespace Praktuchna_3
{
    public class TextProcessor
    {
        // Реверс рядка
        public string Reverse(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        // Підрахунок кількості слів
        public int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;

            string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        // Підрахунок символів 
        public int CountCharacters(string text, bool ignoreWhitespace = true)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            if (!ignoreWhitespace) return text.Length;

            int count = 0;
            foreach (char c in text)
            {
                if (!char.IsWhiteSpace(c))
                {
                    count++;
                }
            }
            return count;
        }

        // Видалення зайвих пробілів
        public string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words); // Join сам вставить рівно по 1 пробілу між словами
        }

        // Перевірка на паліндром
        public bool IsPalindrome(string text, bool ignoreCase = true, bool ignoreSpaces = true)
        {
            if (string.IsNullOrEmpty(text)) return false;

            StringBuilder cleanText = new StringBuilder();
            foreach (char c in text)
            {
                if (ignoreSpaces && char.IsWhiteSpace(c)) continue;

                if (ignoreCase)
                    cleanText.Append(char.ToLower(c));
                else
                    cleanText.Append(c);
            }

            string original = cleanText.ToString();
            string reversed = Reverse(original);

            return original == reversed;
        }

        // Заміна кількох слів за словником 
        public string ReplaceMultiple(string text, Dictionary<string, string> replacements)
        {
            if (string.IsNullOrEmpty(text) || replacements == null) return text;

            StringBuilder sb = new StringBuilder(text);
            foreach (KeyValuePair<string, string> pair in replacements)
            {
                sb.Replace(pair.Key, pair.Value);
            }
            return sb.ToString();
        }

        // Розбиття тексту на речення
        public string[] SplitIntoSentences(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new string[0];

            return text.Split(new char[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        }

        // Генерація простого звіту для групи
        public string BuildGroupReport(StudentGroup group)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ТЕКСТОВИЙ ЗВІТ ГРУПИ ===");
            sb.AppendLine("Дата генерації: " + DateTime.Now.ToString());
            sb.AppendLine("--- Дані студентів ---");
            sb.AppendLine(group.ExportToCsv());
            sb.AppendLine("============================");

            return sb.ToString();
        }

        // Порівняння швидкості string та StringBuilder
        public string ComparePerformance(int iterations)
        {
            Stopwatch sw = new Stopwatch();

            // Тест звичайного string
            sw.Start();
            string s = "";
            for (int i = 0; i < iterations; i++)
            {
                s += "a";
            }
            sw.Stop();
            long stringTime = sw.ElapsedMilliseconds;

            // Тест StringBuilder
            sw.Reset();
            sw.Start();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < iterations; i++)
            {
                sb.Append("a");
            }
            sw.Stop();
            long sbTime = sw.ElapsedMilliseconds;

            return $"Результати ({iterations} ітерацій):\nЗвичайний string: {stringTime} мс\nStringBuilder: {sbTime} мс";
        }
    }
}