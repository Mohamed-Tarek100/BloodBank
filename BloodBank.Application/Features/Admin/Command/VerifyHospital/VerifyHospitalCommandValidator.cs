using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.VerifyHospital
{
    public class VerifyHospitalCommandValidator:AbstractValidator<VerifyHospitalCommand>
    {
        public VerifyHospitalCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Id is required");

            RuleFor(x => x.verified)
                .NotEmpty()
                .WithMessage("Verified Is required");
        }
    }
}
