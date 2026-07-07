using FluentValidation;
using Nestora.Application.DTOs.Property;
using Nestora.Domain.Enums;

namespace Nestora.Application.Validators;

public class CreateListingValidator : AbstractValidator<CreateListingDto>
{
    public CreateListingValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(150).WithMessage("Title cannot exceed 150 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");

        RuleFor(x => x.Governorate)
            .NotEmpty().WithMessage("Governorate is required.")
            .MaximumLength(100).WithMessage("Governorate cannot exceed 100 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("District is required.")
            .MaximumLength(100).WithMessage("District cannot exceed 100 characters.");

        RuleFor(x => x.FullAddress)
            .NotEmpty().WithMessage("Full address is required.")
            .MaximumLength(500).WithMessage("Full address cannot exceed 500 characters.");

        RuleFor(x => x.Area)
            .GreaterThan(0).WithMessage("Area must be greater than 0.");

        RuleFor(x => x.Floor)
            .GreaterThanOrEqualTo(0).WithMessage("Floor must be 0 (ground) or greater.");

        RuleFor(x => x.TotalFloors)
            .GreaterThanOrEqualTo(x => x.Floor).WithMessage("Total floors must be equal to or greater than the listing's floor.");

        RuleFor(x => x.Rooms)
            .GreaterThanOrEqualTo(0).WithMessage("Rooms count must be 0 or greater.");

        RuleFor(x => x.Bathrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Bathrooms count must be 0 or greater.");

        RuleFor(x => x.YearBuilt)
            .InclusiveBetween(1800, DateTime.UtcNow.Year + 1)
            .WithMessage($"Year built must be between 1800 and {DateTime.UtcNow.Year + 1}.");

        RuleFor(x => x.PropertyCategoryId)
            .GreaterThan(0).WithMessage("Property category is required.");

        RuleFor(x => x.PropertyTypeId)
            .GreaterThan(0).WithMessage("Property type is required.");

        // Student Housing Specific Validation (Property Type ID 5 is Student Housing)
        RuleFor(x => x.NearbyUniversity)
            .NotEmpty().WithMessage("Nearby university is required for student housing.")
            .MaximumLength(200).WithMessage("Nearby university name cannot exceed 200 characters.")
            .When(x => x.PropertyTypeId == 5);

        RuleFor(x => x.GenderAssignment)
            .NotNull().WithMessage("Gender assignment is required for student housing.")
            .IsInEnum().WithMessage("Invalid gender assignment value.")
            .When(x => x.PropertyTypeId == 5);

        RuleFor(x => x.SharingType)
            .NotNull().WithMessage("Sharing configuration is required for student housing.")
            .IsInEnum().WithMessage("Invalid sharing type value.")
            .When(x => x.PropertyTypeId == 5);

        RuleFor(x => x.Beds)
            .NotEmpty().WithMessage("At least one bed must be added for student housing.")
            .When(x => x.PropertyTypeId == 5);

        RuleForEach(x => x.Beds)
            .SetValidator(new CreateStudentHousingBedValidator())
            .When(x => x.PropertyTypeId == 5);
    }
}
