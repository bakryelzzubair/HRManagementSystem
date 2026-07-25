namespace HRManagementSystem.Models
{
    internal class Employee
    {
        // Fields declaration
        private int _employeeId;
        private string _FirstName = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private decimal _salary;
        private DateTime _hireDate;
        private DateTime _birthDate;

        // Properties declaration
        public int EmployeeId
        {
            get => _employeeId;
            private set
            {
                // Validation for EmployeeId
                if (value <= 0) throw new ArgumentOutOfRangeException("Error: Employee Id should not be less than 1");
                _employeeId = value;
            }
        }

        public string FirstName
        {
            get => _FirstName;
            private set
            {
                // FirstName validation
                if (string.IsNullOrWhiteSpace(value) && string.IsNullOrEmpty(value)) throw new ArgumentException("Error: First Name should not be empty or whitespace");

                // User input cleaning
                _FirstName = value.Trim().ToUpperInvariant();
            }
        }

        public string LastName
        {
            get => _lastName;
            private set
            {
                // Last Name validation
                if (string.IsNullOrWhiteSpace(value) && string.IsNullOrEmpty(value)) throw new ArgumentException("Error: Last Name should not be empty or whitespace");

                // User input cleaning
                _lastName = value.Trim().ToUpperInvariant();
            }
        }

        public string MiddleName
        {
            get => _middleName;
            private set
            {

                // Middle Name validation
                if (string.IsNullOrWhiteSpace(value) && string.IsNullOrEmpty(value)) throw new ArgumentException("Error: Middle Name should not be empty or whitespace");

                // User input cleaning
                _middleName = value.Trim().ToUpperInvariant();

            }
        }

        public decimal Salary
        {
            get => _salary;
            private set
            {
                if (value < 1) throw new ArgumentOutOfRangeException("Error: Salary should not be less than zero");
                _salary = value;
            }
        }

        public DateTime HireDate
        {
            get => _hireDate;
            private set
            {
                if (DateTime.Compare(value, DateTime.Today) == 1) throw new ArgumentOutOfRangeException("Error: Hire Date should not be in future!!");
                _hireDate = value;
            }
        }

        public int Age { get; private set; }
        public DateTime BirthDate
        {
            get => _birthDate;
            private set
            {
                //int age = DateTime.Today.Year - value.Year;
                //if (DateTime.Compare(DateTime.Today, value.AddYears(age)) > 0) {
                //    age--;
                //    Age = age;
                //}
                if (DateTime.Compare(value, DateTime.Today) > 0) throw new ArgumentOutOfRangeException("Error: Birth Date should not in future");
                _birthDate = value;
            }
        }

        // Constructor
        public Employee(int employeeId, string firstName, string lastName, string middleName, decimal salary, DateTime hireDate, DateTime birthDate)
        {

            EmployeeId = employeeId;
            FirstName = firstName;
            LastName = lastName;
            MiddleName = middleName;
            Salary = salary;
            HireDate = hireDate;
            BirthDate = birthDate;
        }




        // Methods declaration
        public void DisplayEmployeeInfo()
        {

            var fullName = $"{FirstName} {(!string.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")}{LastName}";
            Hr hr = new(BirthDate);

            Console.WriteLine($"Employee ID: {EmployeeId}");
            Console.WriteLine($"Employee Full Name: {fullName}");
            Console.WriteLine($"Employee Salary: {Salary} QR");
            Console.WriteLine($"Hire Date: {HireDate.ToShortDateString()}");
            Console.WriteLine($"Birth Date: {BirthDate.ToShortDateString()} {(hr.IsAgeAccepted ? "Age requirement accepted" : "[Sorry !!Age requirement not accepted]")}\n");
            Console.WriteLine($"");
        }
    }
}
