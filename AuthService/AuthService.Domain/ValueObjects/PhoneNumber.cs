using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
   
    public class PhoneNumber : ValueObject
    {
        private const string phoneRegex = @"^((8|\+7)[\- ]?)?(\(?\d{3}\)?[\- ]?)?[\d\- ]{7,10}$";
        public string Number;
        private PhoneNumber(string number)
        {
            Number = number;
        }
        public static Result<PhoneNumber,string> Create (string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return "Пусто";
            if (Regex.IsMatch(number, phoneRegex) == false)
            {
                return "Некорректный номер";
            }
            return new PhoneNumber(number);
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
           yield return Number;
        }
    }
}
