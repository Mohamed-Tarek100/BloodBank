using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateBasicProfile
{
    public class UpdateBasicProfileCommandValidator : AbstractValidator<UpdateBasicProfileCommand>
    {
        public UpdateBasicProfileCommandValidator()
        {
            RuleFor(x => x.Name)
                .MinimumLength(3)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x.Phone)
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Phone number must be a valid Egyptian mobile number.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x => x.City)
                .MaximumLength(120)
                .When(x => !string.IsNullOrWhiteSpace(x.City));

            RuleFor(x => x.Gender)
                .Must(g => g is null
                    || g.Trim().Equals("Male", StringComparison.OrdinalIgnoreCase)
                    || g.Trim().Equals("Female", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Gender must be Male or Female.")
                .When(x => !string.IsNullOrWhiteSpace(x.Gender));

            RuleFor(x => x.BirthDate)
                .Must(d => !d.HasValue || d.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Birth date cannot be in the future.")
                .When(x => x.BirthDate.HasValue);
        }
    }
}
