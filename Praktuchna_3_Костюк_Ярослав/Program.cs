using System;
using System.Collections.Generic;

namespace Praktuchna_3
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentGroup myGroup = new StudentGroup();
            myGroup.Specialty = "Інженерія програмного забезпечення";

            TextProcessor textProcessor = new TextProcessor();
            AdvancedLogger logger = new AdvancedLogger();

            bool isRunning = true;
            logger.Log("Info", "Програму запущено.");

            while (isRunning)
            {
                Console.WriteLine("\n=== Розширене меню управління групою ===");
                Console.WriteLine("1. Додати студента");
                Console.WriteLine("2. Вивести всіх студентів");
                Console.WriteLine("--- РОБОТА З ТЕКСТОМ ---");
                Console.WriteLine("10. Пошук за фрагментом ПІБ");
                Console.WriteLine("11. Згенерувати повний звіт групи");
                Console.WriteLine("14. Експорт групи у CSV");
                Console.WriteLine("15. Імпорт студентів з текстового блоку");
                Console.WriteLine("16. Переглянути логи системи");
                Console.WriteLine("17. Порівняти продуктивність string vs StringBuilder");
                Console.WriteLine("18. Обробка тексту (реверс, підрахунок)");
                Console.WriteLine("19. Редактор нотаток студента (Undo/Redo)");
                Console.WriteLine("0. Вийти");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть ПІБ студента (3 слова): ");
                        string name = Console.ReadLine();
                        Student newStudent = new Student() { FullName = name, Specialty = myGroup.Specialty };
                        myGroup.AddStudent(newStudent);
                        logger.Log("Info", "Додано нового студента: " + name);
                        Console.WriteLine("Студента успішно додано!");
                        break;

                    case "2":
                        Console.WriteLine("--- Список студентів ---");
                        // Спрощений вивід для прикладу
                        Console.WriteLine(myGroup.ExportToCsv());
                        break;

                    case "10":
                        Console.Write("Введіть фрагмент ПІБ для пошуку: ");
                        string fragment = Console.ReadLine();
                        Console.WriteLine(myGroup.SearchByNameFragment(fragment));
                        logger.Log("Info", "Виконано пошук за фрагментом: " + fragment);
                        break;

                    case "11":
                        Console.WriteLine(textProcessor.BuildGroupReport(myGroup));
                        logger.Log("Info", "Згенеровано звіт групи.");
                        break;

                    case "14":
                        Console.WriteLine("--- Дані CSV ---");
                        Console.WriteLine(myGroup.ExportToCsv());
                        logger.Log("Info", "Виконано експорт у CSV.");
                        break;

                    case "15":
                        Console.WriteLine("Введіть дані студентів (Формат: ПІБ,Спеціальність). Після завершення натисніть Enter двічі:");
                        string rawText = Console.ReadLine();
                        myGroup.ImportStudentsFromText(rawText);
                        Console.WriteLine("Імпорт завершено.");
                        logger.Log("Info", "Виконано імпорт з тексту.");
                        break;

                    case "16":
                        Console.WriteLine("--- Останні логи ---");
                        Console.WriteLine(logger.GetLast(10));
                        break;

                    case "17":
                        Console.WriteLine(textProcessor.ComparePerformance(10000));
                        logger.Log("Info", "Запущено тест продуктивності.");
                        break;

                    case "18":
                        Console.Write("Введіть текст для обробки: ");
                        string text = Console.ReadLine();
                        Console.WriteLine("Реверс: " + textProcessor.Reverse(text));
                        Console.WriteLine("Кількість слів: " + textProcessor.CountWords(text));
                        break;

                    case "19":
                        // Індивідуальний варіант 1: Undo/Redo
                        Console.Write("Введіть точне ПІБ студента для редагування нотаток: ");
                        string studentName = Console.ReadLine();

                        // Спрощений пошук для switch
                        Student foundStudent = null;
                        foreach (var s in myGroup._students) 
                        {
                            if (s.FullName == studentName) foundStudent = s;
                        }

                        if (foundStudent != null)
                        {
                            Console.WriteLine($"Поточна нотатка: {foundStudent.CurrentNote}");
                            Console.WriteLine("1 - Додати текст, 2 - Скасувати (Undo), 3 - Повернути (Redo)");
                            string noteAction = Console.ReadLine();

                            if (noteAction == "1")
                            {
                                Console.Write("Введіть текст: ");
                                foundStudent.AddNote(Console.ReadLine());
                            }
                            else if (noteAction == "2") foundStudent.UndoNote();
                            else if (noteAction == "3") foundStudent.RedoNote();

                            logger.Log("Info", $"Змінено нотатку студента {studentName}");
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "0":
                        isRunning = false;
                        logger.Log("Info", "Програму завершено.");
                        // Зберігаємо логи перед виходом
                        logger.SaveToFile("system_logs.txt");
                        break;

                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
        }
    }
}