
namespace HRManagementSystem.Models
{
    internal class HireingRules
    {
        public void AgeEligable(int age)
        {
            var MinAge = 18;
            var MaxAge = 35;
            var Msg = string.Empty;

            if (!(age >= MinAge && age <= MaxAge)) Msg = "[Sorry: Age is not eligable !!]";
            else Msg = "[Congratulation: Age is eligable !!]";

            Console.WriteLine(Msg);

        }

    }
}
