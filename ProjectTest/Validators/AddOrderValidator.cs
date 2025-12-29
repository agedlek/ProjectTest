using FluentValidation;
using ProjectTest.Dto;
using ProjectTest.Model;
using System.Xml.Linq;

namespace ProjectTest.Validators
{
    public class AddOrderValidator:AbstractValidator<AddOrder>
    {
        public AddOrderValidator()
        {
            RuleFor(x => x.OrderName)
                .NotEmpty().
                WithMessage("Order name is required");

            RuleFor(x => x.OrderSurname)
                .NotEmpty()
                .WithMessage("Order surname is required");

            RuleFor(x => x.OrderAdress)
                .NotEmpty()
                .WithMessage("Order address is required.");
            RuleFor(x => x.OrderLines)
                .NotEmpty()
                .WithMessage("Order must have at least one order line.");

            RuleForEach(x => x.OrderLines)
                .SetValidator(new AddOrderLineValidator());


        }
    }
}
