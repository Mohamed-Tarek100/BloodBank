using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ConfirmEmail
{
    public class ConfirmEmailCommandValidator:AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailCommandValidator()
        {
            RuleFor(x => x.userId)
                .NotEmpty()
                .WithMessage("User Id is required");

            RuleFor(x => x.code)
                .NotEmpty()
                .WithMessage("Code Is Required");

        }
    }
}
