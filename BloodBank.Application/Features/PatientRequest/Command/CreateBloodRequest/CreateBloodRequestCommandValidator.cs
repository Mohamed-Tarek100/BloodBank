using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest
{
    public class CreateBloodRequestCommandValidator:AbstractValidator<CreateBloodRequestCommand>
    {

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedImageExtensions =
        [
            ".jpg",
        ".jpeg",
        ".png"
        ];

        public CreateBloodRequestCommandValidator()
        {
            RuleFor(x => x.BloodTypes)
           .IsInEnum()
           .WithMessage("Invalid blood type.");

            RuleFor(x => x.BloodUnits)
                .InclusiveBetween(1, 6)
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

            RuleFor(x => x.Imaged)
                .Must(file => file is not null && file.Length > 0)
                .WithMessage("Image file cannot be empty.");

            RuleFor(x => x.Imaged)
                .Must(file => file is not null && file.Length <= MaxFileSize)
                .WithMessage("Image size cannot exceed 10 MB.");

            RuleFor(x => x.Imaged)
                .Must(file => file is not null &&
                    AllowedImageExtensions.Contains(
                        Path.GetExtension(file.FileName),
                        StringComparer.OrdinalIgnoreCase))
                .WithMessage("Only JPG and PNG images are allowed.");

            
            RuleFor(x => x.Pdf)
                .Must(pdf => pdf is null || pdf.Length > 0)
                .WithMessage("PDF file cannot be empty.");

            RuleFor(x => x.Pdf)
                .Must(pdf => pdf is null || pdf.Length <= MaxFileSize)
                .WithMessage("PDF size cannot exceed 10 MB.");

            RuleFor(x => x.Pdf)
                .Must(pdf => pdf is null ||
                    Path.GetExtension(pdf.FileName)
                        .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Only PDF files are allowed.");
        }
    }
}
