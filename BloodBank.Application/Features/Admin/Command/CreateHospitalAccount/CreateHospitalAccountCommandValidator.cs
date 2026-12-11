using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.CreateHospitalAccount
{
    public class CreateHospitalAccountCommandValidator:AbstractValidator<CreateHospitalAccountCommand>
    {
        private const string EgyptianPhoneRegex = @"^01[0125][0-9]{8}$";
        public CreateHospitalAccountCommandValidator()
        {

            RuleFor(x => x.HospitalName)
                .NotEmpty().WithMessage("Hospital name is required.")
                .MinimumLength(3).WithMessage("Hospital name must be at least 3 characters.");



            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                ;

          
            RuleFor(x => x.Governorate)
                .NotEmpty().WithMessage("Governorate is required.");


           
            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.");



            RuleFor(x => x.License)
                .NotEmpty()
                .WithMessage("License is required.");
              

          
            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(EgyptianPhoneRegex)
                .WithMessage("Phone must be a valid Egyptian mobile number (010/011/012/015 + 8 digits = 11 digits).");


            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email format is invalid.");
            


         
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            
            RuleFor(x => x.beds)
                .GreaterThan(0).WithMessage("Beds must be greater than zero.")
                .LessThanOrEqualTo(100_000).WithMessage("Beds value is unrealistic.");
        }
    }
}
