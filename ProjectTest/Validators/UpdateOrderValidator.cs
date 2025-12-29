using FluentValidation;
using ProjectTest.Dto;

namespace ProjectTest.Validators
{
    public class UpdateOrderValidator:AbstractValidator<UpdateOrder>
    {
        public UpdateOrderValidator()
        {
            RuleFor(x => x.OrderName)
                .NotEmpty().
                WithMessage("Name is required");

            RuleFor(x => x.OrderSurname)
                .NotEmpty()
                .WithMessage("Surname is required");

            RuleFor(x => x.OrderAdress)
            .NotEmpty()
            .WithMessage("Order is required");
        }

    }
}
