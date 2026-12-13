using Application.DTOs.Requests;
using FluentValidation;
namespace Application.Validators
{
    public class LoginValidator : AbstractValidator<LoginUserDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
           .NotEmpty()
           .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8);
        }
    }
}
