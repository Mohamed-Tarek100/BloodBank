using BloodBank.Domain.Common;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdatePrefs
{
    public class UpdatePrefsCommandValidator : AbstractValidator<UpdatePrefsCommand>
    {
        public UpdatePrefsCommandValidator()
        {
            RuleFor(x => x.Availability)
                .Must(value => string.IsNullOrWhiteSpace(value) || ProfileRules.IsValidAvailability(value))
                .WithMessage("Availability must be available, soon or unavailable.")
                .When(x => !string.IsNullOrWhiteSpace(x.Availability));

            RuleFor(x => x.MaxDistanceKm)
                .InclusiveBetween(1, 60)
                .WithMessage("Maximum distance must be between 1 and 60 km.")
                .When(x => x.MaxDistanceKm.HasValue);
        }
    }
}
