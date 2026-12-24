using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequests
{
    public class GetBloodRequestsQueryValidator:AbstractValidator<GetBloodRequestsQuery>
    {
        public static readonly string[] AllowedSortColumns =
            { "receivedAt", "urgency", "units", "neededBy", "status", "requestNumber" };
        public GetBloodRequestsQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize).InclusiveBetween(1, 50);

            RuleFor(x => x.Status)
                .Must(s => Enum.TryParse<BloodRequestStatus>(s, true, out _))
                .WithMessage("Invalid status")
                .When(x => !string.IsNullOrWhiteSpace(x.Status));

            RuleFor(x => x.BloodType)
                .Must(x=>BloodTypeDisplay.Parse(x)is not null)
                .WithMessage("Invalid blood type")
                .When(x => !string.IsNullOrWhiteSpace(x.BloodType));

            RuleFor(x => x.Search).MaximumLength(100);

            RuleFor(x => x.SortBy)
                .Must(s => AllowedSortColumns.Contains(s, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"SortBy must be one of: {string.Join(", ", AllowedSortColumns)}");

            RuleFor(x => x.SortDirection)
                .Must(d => d.Equals("asc", StringComparison.OrdinalIgnoreCase)
                        || d.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("SortDirection must be asc or desc");
        }
    }
}
