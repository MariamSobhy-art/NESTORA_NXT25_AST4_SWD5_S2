using FluentValidation;
using Nestora.Application.DTOs.Property;

namespace Nestora.Application.Validators;

public class CreateStudentHousingBedValidator : AbstractValidator<CreateStudentHousingBedDto>
{
    public CreateStudentHousingBedValidator()
    {
        RuleFor(b => b.BedNumber)
            .NotEmpty().WithMessage("Bed number is required.")
            .MaximumLength(50).WithMessage("Bed number cannot exceed 50 characters.");

        RuleFor(b => b.BedPrice)
            .GreaterThan(0).WithMessage("Bed price must be greater than 0.");
    }
}
