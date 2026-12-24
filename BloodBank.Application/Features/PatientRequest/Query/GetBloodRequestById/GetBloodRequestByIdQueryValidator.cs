using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequestById
{
    public class GetBloodRequestByIdQueryValidator:AbstractValidator<GetBloodRequestByIdQuery>
    {
        public GetBloodRequestByIdQueryValidator()
        {
            RuleFor(x => x.RequestId)
                .NotEmpty()
                .WithMessage("Request Id Is Required");
        }
    }
}
