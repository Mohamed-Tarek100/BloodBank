using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandValidator:AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("Emai is required")
                .EmailAddress()
                .WithMessage("Please enter valid email");

        }
    }
}
