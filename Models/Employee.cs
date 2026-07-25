namespace HRManagementSystem.Models
{
    internal class Employee
    {
        // Fields declaration
        private int _employeeId;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private decimal _salary;
        private DateTime _hireDate;
        private DateOnly _birthDate;

        // Properties declaration
        public int EmployeeId
        {
            get => _employeeId;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, "Error: Employee Id should not be less than 1");
                _employeeId = value;
            }
        }

        public string FirstName
        {
            get => _firstName;
            private set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Error: First Name should not be empty or whitespace");
                _firstName = value.Trim().ToUpperInvariant();
            }
        }

        public string LastName
        {
            get => _lastName;
            private set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Error: Last Name should not be empty or whitespace");
                _lastName = value.Trim().ToUpperInvariant();
            }
        }

        public string? MiddleName
        {
            get => _middleName;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value)) _middleName = value.Trim().ToUpperInvariant();

            }
        }

        public decimal Salary
        {
            get => _salary;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, "Error: Salary should not be less than zero");
                _salary = value;
            }
        }

        public DateTime HireDate
        {
            get => _hireDate;
            private set
            {
                ArgumentOutOfRangeException.ThrowIfEqual(DateTime.Compare(value, DateTime.Today), 1, "Error: Hire Date should not be in future!!");
                _hireDate = value;
            }
        }

        public int Age { get; private set; }
        public DateOnly BirthDate
        {
            get => _birthDate;
            set
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, today, "Error: Birth Date should not in future");
                _birthDate = value;
            }
        }

        // Constructor
        public Employee(int employeeId, string firstName, string lastName, string middleName, decimal salary, DateTime hireDate, DateOnly birthDate)
        {

            EmployeeId = employeeId;
            FirstName = firstName;
            LastName = lastName;
            MiddleName = middleName;
            Salary = salary;
            HireDate = hireDate;
            BirthDate = birthDate;
            Age = AgeCalc();


        }




        // Methods declaration
        public void DisplayEmployeeInfo()
        {

            var fullName = $"{FirstName} {(!string.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")}{LastName}";
            //HireingPolicy hr = new(BirthDate);

            Console.WriteLine($"Employee ID: {EmployeeId}");
            Console.WriteLine($"Employee Full Name: {fullName}");
            Console.WriteLine($"Employee Salary: {Salary} QR");
            Console.WriteLine($"Hire Date: {HireDate.ToShortDateString()}");
            //Console.WriteLine($"Birth Date: {BirthDate.ToShortDateString()} {(hr.IsAgeAccepted ? "Age requirement accepted" : "[Sorry !!Age requirement not accepted]")}\n");
            Console.WriteLine($"{Age}");
        }

        private int AgeCalc()
        {
            int age = (DateTime.Today.Year - BirthDate.Year);
            if (DateOnly.FromDateTime(DateTime.Today) > BirthDate.AddYears(age)) age--;
            return age;
        }
    }
}
