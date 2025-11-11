using System;
using System.Collections.Generic;
using System.Linq;
using EP_P32.DAL;

namespace EP_P32.DAL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rep = new StRepository();

            while (true)
            {
                Console.WriteLine("======================================");
                Console.WriteLine("1 - Додати студента");
                Console.WriteLine("2 - Вивести всіх студентів");
                Console.WriteLine("3 - Вихід");
                Console.WriteLine("4 - Оновити дані студента");
                Console.WriteLine("5 - Видалити студента");
                Console.WriteLine("======================================");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                if (choice == "1")
                {
                    Console.Write("Введіть ім'я: ");
                    string fullName = Console.ReadLine();

                    Console.Write("Введіть вік: ");
                    int age = int.Parse(Console.ReadLine());

                    Console.Write("Введіть email: ");
                    string email = Console.ReadLine();

                    Console.Write("Введіть оцінки: ");
                    int grades = int.Parse(Console.ReadLine());

                    var student = new Student
                    {
                        FullName = fullName,
                        Age = age,
                        Email = email,
                        Grades = grades
                    };

                    rep.Add(student);
                    Console.WriteLine("Студента додано!\n");
                }
                else if (choice == "2")
                {
                    var students = rep.GetAll().ToList();

                    if (!students.Any())
                    {
                        Console.WriteLine("Немає жодного студента.\n");
                        continue;
                    }

                    Console.WriteLine("------------------------------------------------------");
                    foreach (var st in students)
                    {
                        Console.WriteLine($"ID: {st.Id} | Name: {st.FullName} | Age: {st.Age} | Email: {st.Email} | Grades: {st.Grades}");
                    }
                    Console.WriteLine("------------------------------------------------------\n");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Вихід із програми...");
                    break;
                }
                else if (choice == "4")
                {
                    Console.Write("Введіть ID студента для оновлення: ");
                    int id = int.Parse(Console.ReadLine());

                    var studentToUpdate = rep.GetById(id);
                    if (studentToUpdate == null)
                    {
                        Console.WriteLine("Студента не знайдено!\n");
                        continue;
                    }

                    Console.WriteLine($"Поточне ім'я: {studentToUpdate.FullName}");
                    Console.Write("Нове ім'я (залиш порожнім, щоб не змінювати): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        studentToUpdate.FullName = newName;

                    Console.WriteLine($"Поточний вік: {studentToUpdate.Age}");
                    Console.Write("Новий вік (або Enter, щоб не змінювати): ");
                    string newAgeInput = Console.ReadLine();
                    if (int.TryParse(newAgeInput, out int newAge))
                        studentToUpdate.Age = newAge;

                    Console.WriteLine($"Поточний email: {studentToUpdate.Email}");
                    Console.Write("Новий email (або Enter, щоб не змінювати): ");
                    string newEmail = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newEmail))
                        studentToUpdate.Email = newEmail;

                    Console.WriteLine($"Поточні оцінки: {studentToUpdate.Grades}");
                    Console.Write("Нові оцінки (або Enter, щоб не змінювати): ");
                    string newGradesInput = Console.ReadLine();
                    if (int.TryParse(newGradesInput, out int newGrades))
                        studentToUpdate.Grades = newGrades;

                    rep.Update(studentToUpdate);
                    Console.WriteLine("\nДані студента оновлено!\n");
                }
                else if (choice == "5")
                {
                    Console.Write("Введіть ID студента для видалення: ");
                    int id = int.Parse(Console.ReadLine());

                    var studentToDelete = rep.GetById(id);
                    if (studentToDelete == null)
                    {
                        Console.WriteLine("Студента не знайдено!\n");
                        continue;
                    }

                    Console.Write($"Ви впевнені, що хочете видалити {studentToDelete.FullName}? (yes/no): ");
                    string confirm = Console.ReadLine();

                    if (confirm?.ToLower() == "yes")
                    {
                        rep.Delete(studentToDelete);
                        Console.WriteLine("Студента видалено!\n");
                    }
                    else
                    {
                        Console.WriteLine("Видалення скасовано.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Невідомий вибір! Спробуйте ще раз.\n");
                }
            }
        }
    }
}
