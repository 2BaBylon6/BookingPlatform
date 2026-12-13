using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public class FullName : ValueObject
    {
        public string FirstName { get; }
        public string? SecondName { get; }
        public string LastName { get; } 
       
        private FullName(string firstName,string secondName, string lastName)
        {
            FirstName = firstName;
            SecondName  = secondName;
            LastName = lastName;
        }
        public static Result<FullName, string> Create(
               string firstName,
               string? secondName,
               string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
                return "Фамилия или Имя не могут быть пустыми";

            firstName = firstName.Trim();
            lastName = lastName.Trim();

        
            var normalizedSecondName = string.IsNullOrWhiteSpace(secondName)
                ? null
                : secondName.Trim();

            return new FullName(firstName, normalizedSecondName, lastName);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return SecondName ?? string.Empty;   
            yield return LastName;
        }
    }
}
