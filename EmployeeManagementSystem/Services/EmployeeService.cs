using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService
    {
        private string filePath =
            AppDomain.CurrentDomain.BaseDirectory
                .Replace("\\bin\\Debug\\", "\\")
            + "Data\\employees.json";

        private List<Employee> employees;

        public EmployeeService()
        {
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                employees = JsonConvert.DeserializeObject<List<Employee>>(json);
            }

            if (employees == null)
            {
                employees = new List<Employee>();
            }
        }

        private void SaveToFile()
        {
            string json = JsonConvert.SerializeObject(employees, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
        //add
        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);
            SaveToFile();
        }
        //all read
        public List<Employee> GetAllEmployees()
        {
            return employees;
        }
        //search
        public Employee GetEmployeeById(int id)
        {
            return employees.FirstOrDefault(e => e.Id == id);
        }//update
        public bool UpdateEmployee(Employee emp)
        {
            var e = employees.FirstOrDefault(x => x.Id == emp.Id);
            if (e == null) return false;

            e.Name = emp.Name;
            e.Department = emp.Department;
            e.Salary = emp.Salary;

            SaveToFile();
            return true;
        }//Delete
        public void DeleteEmployee(int id)
        {
            Employee emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                employees.Remove(emp);
                SaveToFile();
            }
        }
    }
}
