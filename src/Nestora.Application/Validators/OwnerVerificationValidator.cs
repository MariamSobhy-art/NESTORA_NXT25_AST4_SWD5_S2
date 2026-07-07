using FluentValidation;
using Nestora.Application.DTOs.User;

namespace Nestora.Application.Validators;

public class OwnerVerificationValidator : AbstractValidator<OwnerVerificationDto>
{
    public OwnerVerificationValidator()
    {
        RuleFor(x => x.NationalIdNumber)
            .NotEmpty().WithMessage("National ID number is required.")
            .Matches(@"^[0-9]{14}$").WithMessage("National ID must be exactly 14 digits.");
    }
}
