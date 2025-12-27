using FluentValidation;
using ProjectTest.Dto;

namespace ProjectTest.Validators
{
    public class UpdateOrderValidator:AbstractValidator<UpdateOrder>
    {
        public UpdateOrderValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().
                WithMessage("Name is required");

            RuleFor(x => x.Surname)
                .NotEmpty()
                .WithMessage("Surname is required");

            RuleFor(x => x.Adress)
            .NotEmpty()
            .WithMessage("Order is required");
        }

    }
}
