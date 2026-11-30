using Microsoft.AspNetCore.Mvc;
using EmployeeMVC.Models;

namespace EmployeeMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "Sanika",
                Department = "IT",
                Salary = 40000
            },

            new Employee
            {
                Id = 2,
                Name = "Rahul",
                Department = "HR",
                Salary = 35000
            }
        };

        // READ
        public IActionResult Index()
        {
            return View(employees);
        }

        // Show Create Page
        public IActionResult Create()
        {
            return View();
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            employee.Id = employees.Count + 1;

            employees.Add(employee);

            return RedirectToAction("Index");
        }

        // Show Edit Page
        public IActionResult Edit(int id)
        {
            Employee? employee =
                employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // UPDATE
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            Employee? existingEmployee =
                employees.FirstOrDefault(e => e.Id == employee.Id);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            Employee? employee =
                employees.FirstOrDefault(e => e.Id == id);

            if (employee != null)
            {
                employees.Remove(employee);
            }

            return RedirectToAction("Index");
        }
    }
}