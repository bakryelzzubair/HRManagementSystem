
namespace HRManagementSystem.Models
{
    internal class Hr
    {
        public DateTime BirthDate;
        public bool IsAgeAccepted = false;

        public Hr(DateTime birthDate)
        {
            BirthDate = birthDate;
            AgeRequirment();
        }

        public void AgeRequirment()
        {
            int age = DateTime.Today.Year - BirthDate.Year;
            if (DateTime.Compare(DateTime.Today, BirthDate.AddYears(age)) > 0)
            {
                age--;
            }
            if (age >= 18 && age <= 35) IsAgeAccepted = true;
        }

    }
}
