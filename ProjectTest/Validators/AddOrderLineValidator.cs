using FluentValidation;
using ProjectTest.Dto;

namespace ProjectTest.Validators
{
    public class AddOrderLineValidator:AbstractValidator<AddOrderLine>
    {

        public AddOrderLineValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product id is required");

            RuleFor(x=> x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}
