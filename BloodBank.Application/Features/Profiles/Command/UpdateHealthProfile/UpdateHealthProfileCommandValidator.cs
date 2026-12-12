using BloodBank.Domain.Common;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateHealthProfile
{
    public class UpdateHealthProfileCommandValidator : AbstractValidator<UpdateHealthProfileCommand>
    {
        public UpdateHealthProfileCommandValidator()
        {
            RuleFor(x => x.BloodType)
                .Must(value => string.IsNullOrWhiteSpace(value) || BloodTypeDisplay.Parse(value) is not null)
                .WithMessage("Blood type must be one of A+, A-, B+, B-, AB+, AB-, O+, O-.")
                .When(x => !string.IsNullOrWhiteSpace(x.BloodType));

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(30m, 300m)
                .WithMessage("Weight must be between 30 and 300 kg.")
                .When(x => x.WeightKg.HasValue);

            RuleFor(x => x.Chronic)
                .MaximumLength(2000)
                .When(x => !string.IsNullOrWhiteSpace(x.Chronic));

            RuleFor(x => x.Meds)
                .MaximumLength(2000)
                .When(x => !string.IsNullOrWhiteSpace(x.Meds));

            RuleFor(x => x.Emergency)
                .MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.Emergency));

            RuleFor(x => x.LastDonation)
                .Must(d => !d.HasValue || d.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Last donation date cannot be in the future.")
                .When(x => x.LastDonation.HasValue);
        }
    }
}
