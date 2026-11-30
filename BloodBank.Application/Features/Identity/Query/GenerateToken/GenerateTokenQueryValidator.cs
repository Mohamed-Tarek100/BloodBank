using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.GenerateToken
{
    public class GenerateTokenQueryValidator :AbstractValidator<GenerateTokenQuery>
    {
        public GenerateTokenQueryValidator()
        {
            RuleFor(x => x.Email)
               .EmailAddress()
               .WithMessage("Please enter Valid Email");
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password Is Required");
        }
    }
}
