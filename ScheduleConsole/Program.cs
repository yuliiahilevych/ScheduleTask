using System.Text;
using Npgsql;
using Schedule_db.Models;
using Schedule_db.Repositories;

namespace ScheduleConsole
{
    internal static class Program
    {
        private static readonly GroupRepository groups = new GroupRepository();
        private static readonly StudentRepository students = new StudentRepository();

        private static int ReadInt(string text)
        {
            while (true)
            {
                Console.Write(text);
                if (int.TryParse(Console.ReadLine(), out int result) && result >= 0)
                    return result;
                Console.WriteLine("Введіть число!");
            }
        }

        private static string ReadText(string text)
        {
            Console.Write(text);
            return Console.ReadLine() ?? "";
        }

        private static string ReadTextOrDefault(string text, string oldValue)
        {
            Console.Write($"{text} [{oldValue}]: ");
            string? value = Console.ReadLine();
            return string.IsNullOrWhiteSpace(value) ? oldValue : value;
        }

        private static int ReadIntOrDefault(string text, int oldValue)
        {
            while (true)
            {
                Console.Write($"{text} [{oldValue}]: ");
                string? value = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(value)) return oldValue;
                if (int.TryParse(value, out int result) && result >= 0) return result;
                Console.WriteLine("Введіть число!");
            }
        }

        private static DateTime? ReadDate(string text, DateTime? oldValue = null, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(text);
                string? value = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(value) && allowEmpty) return oldValue;
                if (DateTime.TryParseExact(value, "yyyy-MM-dd", null,
                        System.Globalization.DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Введіть дату у форматі РРРР-ММ-ДД!");
            }
        }

        private static string Date(DateTime? d) => d?.ToString("yyyy-MM-dd") ?? "";

        private static void PrintGroups(List<StudentGroup> list)
        {
            if (list.Count == 0) { Console.WriteLine("Записів немає."); return; }
            Console.WriteLine("ID | Назва | Курс | К-сть студентів");
            Console.WriteLine(new string('-', 60));
            foreach (var g in list)
                Console.WriteLine($"{g.GroupId} | {g.GroupName} | {g.CourseNumber} | {g.StudentsCount}");
        }

        private static void PrintStudents(List<Student> list)
        {
            if (list.Count == 0) { Console.WriteLine("Записів немає."); return; }
            Console.WriteLine("ID | Прізвище | Ім'я | Email | Дата народження | Група");
            Console.WriteLine(new string('-', 60));
            foreach (var s in list)
                Console.WriteLine($"{s.StudentId} | {s.LastName} | {s.FirstName} | {s.Email} | {Date(s.BirthDate)} | {s.GroupName}");
        }
        private static void ShowGroups() => PrintGroups(groups.GetAll());

        private static void AddGroup()
        {
            var g = new StudentGroup
            {
                GroupName = ReadText("Назва групи: "),
                CourseNumber = ReadInt("Курс (1-6): "),
                StudentsCount = ReadInt("Кількість студентів: ")
            };
            groups.Add(g);
            Console.WriteLine("Групу додано.");
        }

        private static void EditGroup()
        {
            ShowGroups();
            var g = groups.GetById(ReadInt("ID групи: "));
            if (g == null) { Console.WriteLine("Такої групи немає."); return; }

            Console.WriteLine("Натисніть Enter, щоб залишити старе значення.");
            g.GroupName = ReadTextOrDefault("Назва", g.GroupName);
            g.CourseNumber = ReadIntOrDefault("Курс", g.CourseNumber);
            g.StudentsCount = ReadIntOrDefault("Кількість студентів", g.StudentsCount);

            groups.Update(g);
            Console.WriteLine("Групу оновлено.");
        }

        private static void DeleteGroup()
        {
            ShowGroups();
            int id = ReadInt("ID групи: ");
            if (groups.HasStudents(id))
            {
                Console.WriteLine("У цій групі є студенти. Спочатку видаліть їх.");
                return;
            }
            Console.WriteLine(groups.Delete(id) ? "Групу видалено." : "Такої групи немає.");
        }

        private static void ShowStudents() => PrintStudents(students.GetAll());

        private static void ShowStudentsByGroup()
        {
            ShowGroups();
            PrintStudents(students.GetByGroup(ReadInt("ID групи: ")));
        }

        private static void AddStudent()
        {
            ShowGroups();
            var s = new Student
            {
                GroupId = ReadInt("ID групи: "),
                FirstName = ReadText("Ім'я: "),
                LastName = ReadText("Прізвище: "),
                Email = ReadText("Email: "),
                BirthDate = ReadDate("Дата народження (РРРР-ММ-ДД): ")
            };
            students.Add(s);
            Console.WriteLine("Студента додано.");
        }

        private static void EditStudent()
        {
            ShowStudents();
            var s = students.GetById(ReadInt("ID студента: "));
            if (s == null) { Console.WriteLine("Такого студента немає."); return; }

            Console.WriteLine("Натисніть Enter, щоб залишити старе значення.");
            s.GroupId = ReadIntOrDefault("ID групи", s.GroupId ?? 0);
            s.FirstName = ReadTextOrDefault("Ім'я", s.FirstName);
            s.LastName = ReadTextOrDefault("Прізвище", s.LastName);
            s.Email = ReadTextOrDefault("Email", s.Email ?? "");
            s.BirthDate = ReadDate($"Дата народження [{Date(s.BirthDate)}]: ", s.BirthDate, allowEmpty: true);

            students.Update(s);
            Console.WriteLine("Студента оновлено.");
        }

        private static void DeleteStudent()
        {
            ShowStudents();
            Console.WriteLine(students.Delete(ReadInt("ID студента: "))
                ? "Студента видалено."
                : "Такого студента немає.");
        }


        private static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (NpgsqlException e)
            {
                string msg = e is PostgresException pe ? pe.MessageText : e.Message;
                Console.WriteLine("Помилка бази даних: " + msg);
            }
        }

        private static void GroupsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- ГРУПИ ---");
                Console.WriteLine("1. Показати всі групи");
                Console.WriteLine("2. Додати групу");
                Console.WriteLine("3. Редагувати групу");
                Console.WriteLine("4. Видалити групу");
                Console.WriteLine("0. Назад");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1": Run(ShowGroups); break;
                    case "2": Run(AddGroup); break;
                    case "3": Run(EditGroup); break;
                    case "4": Run(DeleteGroup); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт."); break;
                }
            }
        }

        private static void StudentsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- СТУДЕНТИ ---");
                Console.WriteLine("1. Показати всіх студентів");
                Console.WriteLine("2. Студенти певної групи");
                Console.WriteLine("3. Додати студента");
                Console.WriteLine("4. Редагувати студента");
                Console.WriteLine("5. Видалити студента");
                Console.WriteLine("0. Назад");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1": Run(ShowStudents); break;
                    case "2": Run(ShowStudentsByGroup); break;
                    case "3": Run(AddStudent); break;
                    case "4": Run(EditStudent); break;
                    case "5": Run(DeleteStudent); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт."); break;
                }
            }
        }

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n МЕНЮ: ");
                Console.WriteLine("1. Групи");
                Console.WriteLine("2. Студенти");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine();
                if (choice == "1") GroupsMenu();
                else if (choice == "2") StudentsMenu();
                else if (choice == "0" || choice == null) break;
                else Console.WriteLine("Невірний пункт.");
            }

            Console.WriteLine("Роботу завершено.");
        }
    }
}