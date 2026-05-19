using FluentValidation;
using TrustChain.API.DTOs;

namespace TrustChain.API.Validators;

public class CredentialValidator : AbstractValidator<CreateCredentialDto>
{
    public CredentialValidator()
    {
        RuleFor(x => x.PlatformId)
            .GreaterThan(0).WithMessage("Please select a valid platform.");

        RuleFor(x => x.DeliveryCount)
            .GreaterThanOrEqualTo(0).WithMessage("Delivery count cannot be negative.")
            .LessThanOrEqualTo(100000).WithMessage("Delivery count too high.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(0, 5).WithMessage("Rating must be between 0 and 5.");
    }
}