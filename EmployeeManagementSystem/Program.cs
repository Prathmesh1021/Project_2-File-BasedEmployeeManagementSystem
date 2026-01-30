using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            EmployeeService service = new EmployeeService();

            while (true)
            {
                Console.WriteLine("\n=== Employee Management System ===");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Update Employee");
                Console.WriteLine("3. Search Employee");
                Console.WriteLine("4. View All Employees");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Exit");
                Console.Write("Choose option: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddEmployee(service);
                        break;

                    case 4:
                        ViewEmployees(service);
                        break;

                    case 3:
                        SearchEmployee(service);
                        break;

                    case 5:
                        DeleteEmployee(service);
                        break;

                    case 2:
                        UpdateEmployee(service);
                        break;

                    case 6:
                        return;
                }
            }
        }

        static void AddEmployee(EmployeeService service)
        {
            Employee e = new Employee();

            Console.Write("Id: ");
            e.Id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            e.Name = Console.ReadLine();

            Console.Write("Department: ");
            e.Department = Console.ReadLine();

            Console.Write("Salary: ");
            e.Salary = decimal.Parse(Console.ReadLine());

            service.AddEmployee(e);
            Console.WriteLine("Employee Added Successfully");
        }
        static void UpdateEmployee(EmployeeService service)
        {
            Console.Write("Enter Employee ID to Update: ");
            int id = int.Parse(Console.ReadLine());

            Employee existing = service.GetEmployeeById(id);
            if (existing == null)
            {
                Console.WriteLine(" Employee Not Found");
                return;
            }

            Employee e = new Employee();
            e.Id = id;

            Console.Write("New Name: ");
            e.Name = Console.ReadLine();

            Console.Write("New Department: ");
            e.Department = Console.ReadLine();

            Console.Write("New Salary: ");
            e.Salary = decimal.Parse(Console.ReadLine());

            bool updated = service.UpdateEmployee(e);

            if (updated)
                Console.WriteLine("Employee Updated Successfully");
            else
                Console.WriteLine("Update Failed");
        }
        static void SearchEmployee(EmployeeService service)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Employee emp = service.GetEmployeeById(id);
            if (emp != null)
                Console.WriteLine($"{emp.Id} | {emp.Name} | {emp.Department} | {emp.Salary}");
            else
                Console.WriteLine("Employee Not Found");
        }
        static void ViewEmployees(EmployeeService service)
        {
            List<Employee> list = service.GetAllEmployees();

            foreach (Employee e in list)
            {
                Console.WriteLine($"{e.Id} | {e.Name} | {e.Department} | {e.Salary}");
            }
        }
        static void DeleteEmployee(EmployeeService service)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            service.DeleteEmployee(id);
            Console.WriteLine("Employee Deleted");
        }
    }
}
