using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest
{
    public class CreateBloodRequestCommandValidator:AbstractValidator<CreateBloodRequestCommand>
    {
        public CreateBloodRequestCommandValidator()
        {
            RuleFor(x => x.BloodTypes)
           .IsInEnum()
           .WithMessage("Invalid blood type.");

            RuleFor(x => x.BloodUnits)
                .InclusiveBetween(1, 4)
                .WithMessage("Blood units must be between 1 and 4.");

            RuleFor(x => x.Urgency)
                .IsInEnum()
                .WithMessage("Invalid request urgency.");

            RuleFor(x => x.Reason)
                .NotEmpty()
                .WithMessage("Reason is required.")
                .MaximumLength(1000)
                .WithMessage("Reason cannot exceed 1000 characters.");

            RuleFor(x => x.HospitalId)
                .NotEmpty()
                .WithMessage("Hospital ID is required.");

            RuleFor(x => x.Imaged)
                .NotNull()
                .WithMessage("Image file is required.");

            RuleFor(x => x.Pdf)
                .Must(pdf => pdf is null || pdf.Length > 0)
                .WithMessage("PDF file cannot be empty.");
        }
    }
}
