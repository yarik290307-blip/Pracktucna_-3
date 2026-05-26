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
                Console.WriteLine("2. Видалити студента");
                Console.WriteLine("3. Вивести всіх студентів");
                Console.WriteLine("4. Пошук студента");
                Console.WriteLine("5. Редагування даних студента");
                Console.WriteLine("6. Відмінники / ті, хто має < 6 балів");
                Console.WriteLine("7. Статистика групи");
                Console.WriteLine("8. Зберегти дані");
                Console.WriteLine("9. Завантажити дані");
                Console.WriteLine("10. Пошук за фрагментом ПІБ");
                Console.WriteLine("11. Згенерувати повний звіт групи (StringBuilder)");
                Console.WriteLine("12. Нормалізувати нотатки всіх студентів");
                Console.WriteLine("13. Перевірити паліндроми в нотатках");
                Console.WriteLine("14. Експорт групи у CSV");
                Console.WriteLine("15. Імпорт студентів з текстового блоку");
                Console.WriteLine("16. Переглянути логи системи");
                Console.WriteLine("17. Порівняти продуктивність string vs StringBuilder");
                Console.WriteLine("18. Обробка тексту (реверс, підрахунок слів тощо)");
                Console.WriteLine("19. Вийти");
                Console.WriteLine("20. [Варіант 1] Редактор нотаток студента (Undo/Redo)");
                Console.WriteLine("--- РОБОТА З ПОРТАМИ (ПР №2) ---");
                Console.WriteLine("21. Відкрити порт");
                Console.WriteLine("22. Закрити порт");
                Console.WriteLine("23. Записати в порт");
                Console.WriteLine("24. Прочитати з порту");
                Console.WriteLine("25. Сканувати матрицю");
                Console.WriteLine("26. Призначити студента на порт");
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
                        Console.Write("Введіть точне ПІБ студента для видалення: ");
                        string nameToRemove = Console.ReadLine();
                        Student studentToRemove = null;
                        foreach (var s in myGroup._students)
                        {
                            if (s.FullName == nameToRemove) studentToRemove = s;
                        }

                        if (studentToRemove != null)
                        {
                            myGroup._students.Remove(studentToRemove); 
                            Console.WriteLine("Студента успішно видалено!");
                            logger.Log("Info", "Видалено студента: " + nameToRemove);
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("--- Список студентів ---");
                        Console.WriteLine(myGroup.ExportToCsv());
                        break;

                    case "4":
                        Console.Write("Введіть точне ПІБ студента для пошуку: ");
                        string searchName = Console.ReadLine();
                        Student foundForSearch = null;
                        foreach (var s in myGroup._students)
                        {
                            if (s.FullName == searchName) foundForSearch = s;
                        }

                        if (foundForSearch != null)
                        {
                            Console.WriteLine(foundForSearch.GetFormattedInfo(true));
                            logger.Log("Info", "Знайдено студента: " + searchName);
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "5":
                        Console.Write("Введіть точне ПІБ студента для редагування: ");
                        string editName = Console.ReadLine();
                        Student editStudent = null;
                        foreach (var s in myGroup._students)
                        {
                            if (s.FullName == editName) editStudent = s;
                        }

                        if (editStudent != null)
                        {
                            Console.Write("Введіть нову спеціальність: ");
                            editStudent.Specialty = Console.ReadLine();
                            Console.WriteLine("Дані успішно оновлено!");
                            logger.Log("Info", "Оновлено дані студента: " + editName);
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "6":
                        Console.WriteLine("--- Відмінники ---");
                        foreach (var s in myGroup._students)
                        {
                            if (s.IsExcellent()) Console.WriteLine(s.GetFormattedInfo());
                        }

                        Console.WriteLine("--- Ті, хто має низький бал (< 60 балів) ---");
                        foreach (var s in myGroup._students)
                        {
                            if (s.GetAverageLabGrade() < 60 && s.GetAverageLabGrade() > 0)
                            {
                                Console.WriteLine(s.GetFormattedInfo());
                            }
                        }
                        logger.Log("Info", "Виведено списки за успішністю.");
                        break;

                    case "7":
                        Console.WriteLine("--- Статистика групи ---");
                        Console.WriteLine($"Загальна кількість студентів: {myGroup._students.Count}");

                        double totalSum = 0;
                        foreach (var s in myGroup._students)
                        {
                            totalSum += s.GetAverageLabGrade();
                        }

                        double groupAvg = myGroup._students.Count > 0 ? totalSum / myGroup._students.Count : 0;
                        Console.WriteLine($"Середній бал по групі: {groupAvg:F2}");
                        logger.Log("Info", "Виведено статистику групи.");
                        break;

                    case "8":
                        try
                        {
                            System.IO.File.WriteAllText("students_data.csv", myGroup.ExportToCsv());
                            Console.WriteLine("Дані успішно збережено у файл 'students_data.csv'!");
                            logger.Log("Info", "Дані збережено у файл students_data.csv");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Помилка при збереженні: " + ex.Message);
                            logger.Log("Error", "Помилка збереження: " + ex.Message);
                        }
                        break;

                    case "9":
                        try
                        {
                            if (System.IO.File.Exists("students_data.csv"))
                            {
                                string[] lines = System.IO.File.ReadAllLines("students_data.csv");
                                myGroup._students.Clear(); 

                                // Починаємо з 1, щоб пропустити заголовок CSV
                                for (int i = 1; i < lines.Length; i++)
                                {
                                    string[] parts = lines[i].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (parts.Length >= 2)
                                    {
                                        Student s = new Student() { FullName = parts[0].Trim(), Specialty = parts[1].Trim() };
                                        myGroup.AddStudent(s);
                                    }
                                }
                                Console.WriteLine("Дані успішно завантажено з 'students_data.csv'!");
                                logger.Log("Info", "Дані завантажено з файлу students_data.csv");
                            }
                            else
                            {
                                Console.WriteLine("Файл 'students_data.csv' не знайдено. Спочатку збережіть дані (Пункт 8).");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Помилка при завантаженні: " + ex.Message);
                            logger.Log("Error", "Помилка завантаження: " + ex.Message);
                        }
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

                    case "12":
                        foreach (var s in myGroup._students)
                        {
                            if (!string.IsNullOrEmpty(s.CurrentNote))
                            {
                                // Очищаємо нотатки від зайвих пробілів
                                string normalized = textProcessor.Normalize(s.CurrentNote);
                                s.AddNote(" [Нормалізовано] ");
                            }
                        }
                        Console.WriteLine("Нотатки всіх студентів нормалізовано.");
                        logger.Log("Info", "Нормалізовано нотатки студентів.");
                        break;

                    case "13":
                        Console.WriteLine("--- Перевірка паліндромів у нотатках ---");
                        foreach (var s in myGroup._students)
                        {
                            if (!string.IsNullOrEmpty(s.CurrentNote))
                            {
                                bool isPal = textProcessor.IsPalindrome(s.CurrentNote);
                                Console.WriteLine($"Студент: {s.FullName} | Паліндром: {(isPal ? "ТАК" : "НІ")}");
                            }
                        }
                        logger.Log("Info", "Виконано перевірку паліндромів.");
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
                        isRunning = false;
                        logger.Log("Info", "Програму завершено.");
                        logger.SaveToFile("system_logs.txt");
                        break;

                    case "20":
                        // Індивідуальний варіант 1: Undo/Redo
                        Console.Write("Введіть точне ПІБ студента для редагування нотаток: ");
                        string studentName = Console.ReadLine();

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

                    case "21":
                        Console.Write("Рядок порту (0-15): ");
                        int rOpen = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Стовпець порту (0-15): ");
                        int cOpen = Convert.ToInt32(Console.ReadLine());
                        myGroup.Matrix.OpenPort(rOpen, cOpen);
                        Console.WriteLine("Команду на відкриття надіслано.");
                        break;

                    case "22":
                        Console.WriteLine("Порт успішно закрито та очищено.");
                        break;

                    case "23":
                        Console.Write("Рядок порту (0-15): ");
                        int rWrite = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Стовпець порту (0-15): ");
                        int cWrite = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Введіть число (0-255) для запису: ");
                        byte bWrite = Convert.ToByte(Console.ReadLine());
                        byte[] dataWrite = new byte[] { bWrite };
                        myGroup.Matrix.WriteToPort(rWrite, cWrite, dataWrite);
                        Console.WriteLine("Дані записано в буфер.");
                        break;

                    case "24":
                        Console.Write("Рядок порту (0-15): ");
                        int rRead = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Стовпець порту (0-15): ");
                        int cRead = Convert.ToInt32(Console.ReadLine());
                        byte[] dataRead = myGroup.Matrix.ReadFromPort(rRead, cRead);
                        if (dataRead.Length > 0)
                        {
                            Console.WriteLine("Прочитано перший байт з буфера: " + dataRead[0]);
                        }
                        break;

                    case "25":
                        myGroup.Matrix.ScanMatrix();
                        break;

                    case "26":
                        Console.Write("Введіть ім'я студента: ");
                        string sName = Console.ReadLine();
                        Student sAssign = myGroup.FindStudentByName(sName);
                        if (sAssign != null)
                        {
                            Console.Write("Рядок порту (0-15): ");
                            int pRow = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Стовпець порту (0-15): ");
                            int pCol = Convert.ToInt32(Console.ReadLine());
                            myGroup.AssignStudentToPort(sAssign, pRow, pCol);
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
        }
    }
}
     