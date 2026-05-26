using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktuchna_3
{
    public enum StudentStatus
    {
        Active,
        AcademicLeave,
        Expelled,
        Graduated
    }

    public class Student
    {
        private string _fullName;

        //  Стек для збереження станів нотатки 
        private Stack<string> _undoStack = new Stack<string>();
        private Stack<string> _redoStack = new Stack<string>();

        public string CurrentNote { get; private set; } = "";

        public string FullName
        {
            get { return _fullName; }
            set
            {
                string[] parts = value.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    _fullName = value;
                }
                else
                {
                    _fullName = value;
                    Console.WriteLine("Помилка: ПІБ має містити щонайменше три слова (Прізвище, Ім'я, По батькові).");
                }
            }
        }

        public string RecordBookNumber { get; set; }
        public required string Specialty { get; set; }
        public byte[] LabGrades { get; set; } = new byte[10];
        public int AssignedPortRow { get; set; } = -1;
        public int AssignedPortCol { get; set; } = -1;

        public double AverageGrade
        {
            get { return GetAverageLabGrade(); }
        }

        public bool IsExcellent()
        {
            return GetAverageLabGrade() >= 90; 
        }

       
        public void AddLabGrade(int labIndex, byte grade)
        {
            if (labIndex >= 0 && labIndex < LabGrades.Length)
            {
                LabGrades[labIndex] = grade;
            }
        }

        public double GetAverageLabGrade()
        {
            int sum = 0;
            int count = 0;
            for (int i = 0; i < LabGrades.Length; i++)
            {
                if (LabGrades[i] > 0)
                {
                    sum += LabGrades[i];
                    count++;
                }
            }
            if (count == 0) return 0;
            return (double)sum / count;
        }

        public string GetFormattedInfo(bool detailed = false)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Студент: ");
            sb.Append(FullName);
            sb.Append(" | Спеціальність: ");
            sb.Append(Specialty);

            if (detailed)
            {
                sb.AppendLine();
                sb.Append("  Сер. бал: ");
                sb.Append(GetAverageLabGrade());
                sb.AppendLine();
                sb.Append("  Нотатка: ");
                sb.Append(CurrentNote);
            }
            return sb.ToString();
        }

        public bool ContainsKeyword(string keyword)
        {
            if (string.IsNullOrEmpty(CurrentNote))
            {
                return false;
            }
            return CurrentNote.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public void AddNote(string text)
        {
            _undoStack.Push(CurrentNote);
            _redoStack.Clear();
            CurrentNote += text + " ";
        }

        public void UndoNote()
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push(CurrentNote);
                CurrentNote = _undoStack.Pop();
                Console.WriteLine("Дію скасовано (Undo).");
            }
            else
            {
                Console.WriteLine("Немає дій для скасування.");
            }
        }

        public void RedoNote()
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push(CurrentNote);
                CurrentNote = _redoStack.Pop();
                Console.WriteLine("Дію повернено (Redo).");
            }
            else
            {
                Console.WriteLine("Немає дій для повернення.");
            }
        }
    }
}