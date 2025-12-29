using FluentValidation;
using ProjectTest.Dto;

namespace ProjectTest.Validators
{
    public class UpdateProductValidator:AbstractValidator<UpdateProduct>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty()
                .MinimumLength(2);

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0);

            RuleFor(x => x.QuantityInStock)
                .GreaterThanOrEqualTo(0);
        }

    }
}
