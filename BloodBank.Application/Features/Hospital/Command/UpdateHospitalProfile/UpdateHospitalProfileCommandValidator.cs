using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Command.UpdateHospitalProfile
{
 

    namespace BloodBank.Application.Features.Hospital.Command.UpdateHospitalProfile
    {
        public sealed class UpdateHospitalProfileCommandValidator
            : AbstractValidator<UpdateHospitalProfileCommand>
        {
            
            private static readonly string[] LandlineAreaCodes =
            {
            "02", "03",
            "040", "041", "042", "043", "044", "045", "046", "047", "048",
            "050", "051", "052", "053", "054", "055", "056", "057", "058", "059",
            "060", "062", "063", "064", "065", "066", "067", "068", "069",
            "084", "085", "086", "088", "089",
            "092", "093", "095", "096", "097", "098"
        };

            public UpdateHospitalProfileCommandValidator()
            {
                RuleFor(x => x.phone)
                    .Must(BeValidEgyptianPhone)
                    .WithMessage("Phone must be a valid Egyptian mobile " +
                                 "(010/011/012/015 + 8 digits, 11 total) " +
                                 "or a valid Egyptian landline with area code.")
                    .When(x => !string.IsNullOrWhiteSpace(x.phone));

                RuleFor(x => x.email)
                    .EmailAddress()
                    .WithMessage("Invalid email address.")
                    
                    .When(x => !string.IsNullOrWhiteSpace(x.email));


                RuleFor(x => x.beds)
                    .GreaterThan(0)
                    .WithMessage("Beds must be a positive number.")
                    .LessThanOrEqualTo(100_000)
                    .When(x => x.beds.HasValue);
            }

            private static bool BeValidEgyptianPhone(string? phone)
            {
                if (string.IsNullOrWhiteSpace(phone))
                    return true;

                var value = phone.Trim();

              
                if (!value.All(char.IsDigit))
                    return false;

                
                if (value.Length == 11 &&
                    (value.StartsWith("010") ||
                     value.StartsWith("011") ||
                     value.StartsWith("012") ||
                     value.StartsWith("015")))
                {
                    return true;
                }

               
                foreach (var code in LandlineAreaCodes)
                {
                    if (!value.StartsWith(code))
                        continue;

                    var rest = value.Substring(code.Length);
                    if (rest.Length is 7 or 8 && rest.All(char.IsDigit))
                        return true;
                }

                return false;
            }
        }
    }
}
