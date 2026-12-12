using BloodBank.Application.Features.Profiles.Command.UpdateBasicProfile;
using BloodBank.Application.Features.Profiles.Command.UpdateDonorProfile;
using BloodBank.Application.Features.Profiles.Command.UpdateHealthProfile;
using BloodBank.Application.Features.Profiles.Command.UpdatePrefs;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Application.Features.Profiles.Query.GetDonorProfile;
using BloodBank.Application.Features.Profiles.Query.GetMyProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{
    [Route("api")]
    [Authorize]
    public class ProfileController(ISender sender) : ApiContorller
    {
        [HttpGet("me/profile")]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetMyProfileQuery(), cancellationToken);

            return result.Match(x => Success(x, "Get Profile Go Successfully"), Problem);
        }

        [HttpPatch("profile/basic")]
        public async Task<IActionResult> UpdateBasicProfile(
            [FromBody] UpdateBasicProfileRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateBasicProfileCommand(
                request.Name,
                request.Phone,
                request.City,
                request.BirthDate,
                request.Gender);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Basic Profile Go Successfully"), Problem);
        }

        [HttpPatch("profile/health")]
        public async Task<IActionResult> UpdateHealthProfile(
            [FromBody] UpdateHealthProfileRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateHealthProfileCommand(
                request.BloodType,
                request.WeightKg,
                request.Chronic,
                request.Meds,
                request.LastDonation,
                request.Emergency);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Health Profile Go Successfully"), Problem);
        }

        [HttpPatch("profile/prefs")]
        public async Task<IActionResult> UpdatePrefs(
            [FromBody] UpdatePrefsRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdatePrefsCommand(
                request.Availability,
                request.MaxDistanceKm,
                request.EmergencyNotifs,
                request.Complete);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Profile Preferences Go Successfully"), Problem);
        }

        [HttpGet("donor/profile")]
        [Authorize(Roles = "Donor")]
        public async Task<IActionResult> GetDonorProfile(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetDonorProfileQuery(), cancellationToken);

            return result.Match(x => Success(x, "Get Donor Profile Go Successfully"), Problem);
        }

        [HttpPatch("donor/profile")]
        [Authorize(Roles = "Donor")]
        public async Task<IActionResult> UpdateDonorProfile(
            [FromBody] UpdateDonorProfileRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateDonorProfileCommand(
                request.Phone,
                request.City,
                request.WeightKg,
                request.LastDonation,
                request.Availability);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Donor Profile Go Successfully"), Problem);
        }
    }
}
