using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.UpdateDonorBasicProfile
{
    public class UpdateDonorBasicProfileCommandValidator:AbstractValidator<UpdateDonorBasicProfileCommand>
    {
        public UpdateDonorBasicProfileCommandValidator()
        {

            RuleFor(x => x.Name)
                .MinimumLength(3).WithMessage("Name must be at least 3 characters.");
                
                

           

            RuleFor(x => x.Phone)
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Phone number must be a valid Egyptian mobile number.")
                
                .When(x => x.Phone is not null);

           
            RuleFor(x => x.BloodType)
                .IsInEnum().WithMessage("Blood type is not valid.")
                .Must(bt => bt != default).WithMessage("Blood type is not valid.")
                .When(x => x.BloodType.HasValue);
        }


        //
        
        
    }
}
