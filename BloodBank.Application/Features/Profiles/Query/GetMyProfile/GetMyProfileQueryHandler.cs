using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Query.GetMyProfile
{
    public class GetMyProfileQueryHandler(
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<GetMyProfileQuery, Result<ProfileDto>>
    {
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<ProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ApplicationErrors.UserIdClaimInvalid;

            return await _profileBuilder.BuildAsync(_user.Id!, cancellationToken);
        }
    }
}
