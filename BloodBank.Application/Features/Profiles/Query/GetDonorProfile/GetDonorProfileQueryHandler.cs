using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Query.GetDonorProfile
{
    public class GetDonorProfileQueryHandler(
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<GetDonorProfileQuery, Result<DonorProfileResponseDto>>
    {
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<DonorProfileResponseDto>> Handle(GetDonorProfileQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ApplicationErrors.UserIdClaimInvalid;

            return await _profileBuilder.BuildDonorAsync(_user.Id!, cancellationToken);
        }
    }
}
