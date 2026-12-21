using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.SteupDonorHelthProfile
{
    public class SetupDonorHealthProfileCommandValidator:AbstractValidator<SetupDonorHelthProfileCommand>
    {
        public SetupDonorHealthProfileCommandValidator()
        {
            RuleFor(x => x.BirthDate)
                .NotEqual(default(DateOnly)).WithMessage("Birth date is required.")
                .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Birth date cannot be in the future.");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Gender must be Male or Female.");

            RuleFor(x => x.BloodTypes)
                .IsInEnum().WithMessage("Blood type is invalid.");

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(50, 300).WithMessage("Weight must be between 50 and 300 kg.");

            
            When(x => x.HasDonatedBefore, () =>
            {
                RuleFor(x => x.PreviousDonationCount)
                    .NotNull().WithMessage("Previous donation count is required when the donor has donated before.")
                    .GreaterThanOrEqualTo(0).WithMessage("Previous donation count must be 0 or more.");
            });

            RuleFor(x => x.LastDonationDate)
                .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Last donation date cannot be in the future.")
                .When(x => x.LastDonationDate.HasValue);

            
            RuleFor(x => x.HasAnemia)
                .IsInEnum().WithMessage("Anemia status is invalid.");

            RuleFor(x => x.TakesMedicationRegularly)
                .NotNull().WithMessage("Regular medication status is required.")
                .IsInEnum().WithMessage("Regular medication status is invalid.");

            RuleFor(x => x.PregnancyStatus)
                .IsInEnum().WithMessage("Pregnancy status is invalid.");

          
            When(x => x.HasChronicDisease, () =>
            {
                RuleFor(x => x.ChronicDiseaseDetails)
                    .NotEmpty().WithMessage("Chronic disease details are required.")
                    .MaximumLength(2000).WithMessage("Chronic disease details must not exceed 2000 characters.");
            });

            When(x => x.WasPreventedFromDonating, () =>
            {
                RuleFor(x => x.PreventionReason)
                    .NotEmpty().WithMessage("Prevention reason is required.")
                    .MaximumLength(2000).WithMessage("Prevention reason must not exceed 2000 characters.");
            });

            When(x => x.HasAllergy, () =>
            {
                RuleFor(x => x.AllergyDetails)
                    .NotEmpty().WithMessage("Allergy details are required.")
                    .MaximumLength(2000).WithMessage("Allergy details must not exceed 2000 characters.");
            });

            When(x => x.HadRecentSurgery, () =>
            {
                RuleFor(x => x.SurgeryDetails)
                    .NotEmpty().WithMessage("Surgery details are required.")
                    .MaximumLength(2000).WithMessage("Surgery details must not exceed 2000 characters.");
            });
        }
    }
    
}
