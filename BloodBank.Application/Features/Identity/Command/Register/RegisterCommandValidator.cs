using BloodBank.Application.Common.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.Register
{
    public class RegisterCommandValidator:AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .MinimumLength(3)
                .MaximumLength(100);

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Phone number must be a valid Egyptian mobile number.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Invalid email address.")
                .MaximumLength(256);

            RuleFor(x => x.Password)
     .NotEmpty()
         .WithMessage("Password is required.")
     .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");


            RuleFor(x => x.Governorate)
               .NotEmpty()
               .WithMessage("Governorate is required.");

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("City is required.");

            RuleFor(x => x.UserType)
                .IsInEnum()
                .WithMessage("Invalid user type.")
                .Must(x => x != UserTypes.Admin)
                .WithMessage("Admin registration is not allowed.");


        }
    }
}
