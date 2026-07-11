using System;
using System.Collections.Generic;

namespace Hw_10
{
    class Employee
    {
        public string Name;
        public string Position;
        public double Salary;
        public string Email;

        public Employee(string name, string position, double salary, string email)
        {
            Name = name;
            Position = position;
            Salary = salary;
            Email = email;
        }
    }

    internal class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void AddEmployee()
        {
            employees.Add(new Employee("Іван", "Менеджер", 20000, "ivan@gmail.com"));
            employees.Add(new Employee("Петро", "Програміст", 35000, "petro@gmail.com"));
            employees.Add(new Employee("Олена", "Бухгалтер", 25000, "olena@gmail.com"));

            Console.WriteLine("Співробітників додано.\n");
        }

        static void ShowEmployees()
        {
            Console.WriteLine("Список співробітників:");

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.Name} | {emp.Position} | {emp.Salary} | {emp.Email}");
            }

            Console.WriteLine();
        }

        static void DeleteEmployee(string name)
        {
            employees.RemoveAll(x => x.Name == name);
            Console.WriteLine("Співробітника видалено.\n");
        }

        static void EditEmployee(string name)
        {
            foreach (Employee emp in employees)
            {
                if (emp.Name == name)
                {
                    emp.Salary = 40000;
                    Console.WriteLine("Зарплату змінено.\n");
                }
            }
        }

        static void FindEmployee(string name)
        {
            foreach (Employee emp in employees)
            {
                if (emp.Name == name)
                {
                    Console.WriteLine("Знайдено:");
                    Console.WriteLine($"{emp.Name} | {emp.Position} | {emp.Salary} | {emp.Email}\n");
                }
            }
        }

        static void SortEmployees()
        {
            employees.Sort((a, b) => a.Name.CompareTo(b.Name));

            Console.WriteLine("Відсортовано за ПІБ.\n");
        }

        static void Main(string[] args)
        {
            AddEmployee();

            ShowEmployees();

            FindEmployee("Петро");

            EditEmployee("Іван");
            ShowEmployees();

            SortEmployees();
            ShowEmployees();

            DeleteEmployee("Олена");
            ShowEmployees();

            Console.ReadKey();
        }
    }
}