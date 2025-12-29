using FluentValidation;
using ProjectTest.Dto;

namespace ProjectTest.Validators
{
    public class AddProductValidator: AbstractValidator<AddProduct>
    {
        public AddProductValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty()
                .MinimumLength(2);

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0);

            RuleFor(x=> x.QuantityInStock)
                .GreaterThanOrEqualTo(0);
        }
    }
}
