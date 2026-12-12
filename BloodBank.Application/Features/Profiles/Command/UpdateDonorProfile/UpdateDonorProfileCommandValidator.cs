using BloodBank.Domain.Common;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateDonorProfile
{
    public class UpdateDonorProfileCommandValidator : AbstractValidator<UpdateDonorProfileCommand>
    {
        public UpdateDonorProfileCommandValidator()
        {
            RuleFor(x => x.Phone)
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Phone number must be a valid Egyptian mobile number.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x => x.City)
                .MaximumLength(120)
                .When(x => !string.IsNullOrWhiteSpace(x.City));

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(30m, 300m)
                .WithMessage("Weight must be between 30 and 300 kg.")
                .When(x => x.WeightKg.HasValue);

            RuleFor(x => x.LastDonation)
                .Must(d => !d.HasValue || d.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Last donation date cannot be in the future.")
                .When(x => x.LastDonation.HasValue);

            RuleFor(x => x.Availability)
                .Must(value => string.IsNullOrWhiteSpace(value) || ProfileRules.IsValidAvailability(value))
                .WithMessage("Availability must be available, soon or unavailable.")
                .When(x => !string.IsNullOrWhiteSpace(x.Availability));
        }
    }
}
