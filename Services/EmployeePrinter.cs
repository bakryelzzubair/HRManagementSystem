using HRManagementSystem.Models;

namespace HRManagementSystem.Services
{
    internal class EmployeePrinter
    {
        public void Printer(Employee employee)
        {
            var fullName = $"{employee.FirstName} {(!string.IsNullOrEmpty(employee.MiddleName) ? employee.MiddleName + " " : "")}{employee.LastName}";
            Console.WriteLine($"Employee ID: {employee.EmployeeId}");
            Console.WriteLine($"Employee Full Name: {fullName}");
            Console.WriteLine($"Employee Salary: {employee.Salary} QR");
            Console.WriteLine($"Hire Date: {employee.HireDate:d}");
            Console.WriteLine($"Birth Date: {employee.BirthDate}");
            Console.WriteLine($"Birth Date: {employee.Age}");
        }
    }
}
