using Application.DTOs.Requests;
using FluentValidation;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserRequestValidator()
    {
        
        When(x => x.Email != null, () =>
        {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Некорректный email")
                .MaximumLength(255);
        });

        When(x => x.Password != null, () =>
        {
            RuleFor(x => x.Password)
            .MinimumLength(8).WithMessage("Пароль не может быть короче 8 символов");              
        });


        
      

        
    }
}