using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Query.GetHospitalById
{
    public class GetHospitalByIdQueryValidator:AbstractValidator<GetHospitalByIdQuery>
    {
        public GetHospitalByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Id is required");
        }
    }
}
