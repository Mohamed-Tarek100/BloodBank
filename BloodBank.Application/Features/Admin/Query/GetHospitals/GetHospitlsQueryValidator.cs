using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Query.GetHospitals
{
    public class GetHospitlsQueryValidator:AbstractValidator<GetHospitalsQuery>
    {
        public GetHospitlsQueryValidator()
        {
            RuleFor(x => x.Page)
          .GreaterThan(0)
          .WithMessage("Page must be greater than zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.SearchTerm)
                .MaximumLength(100)
                .WithMessage("Search term cannot exceed 100 characters.");

            RuleFor(x => x.Sort)
                .MaximumLength(50)
                .WithMessage("Sort field cannot exceed 50 characters.");

            RuleFor(x => x.Dir)
                .Must(dir =>
                    dir.Equals("asc", StringComparison.OrdinalIgnoreCase) ||
                    dir.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sort direction must be either 'asc' or 'desc'.");

            
        }
    }
}
