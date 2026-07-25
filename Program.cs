using HRManagementSystem.Models;
using HRManagementSystem.Services;

Employee employee = new(1, "abubakr", "ahmed", "", 5000, DateTime.Parse("2026-07-23"), DateOnly.Parse("1993-03-19"));
EmployeePrinter employeePrinter = new();
HireingRules hireingRules = new();

employeePrinter.Printer(employee);

hireingRules.AgeEligable(employee.Age);

