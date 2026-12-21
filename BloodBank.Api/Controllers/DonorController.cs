using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Command.SteupDonorHelthProfile;
using BloodBank.Application.Features.Donor.Command.UpdateDonorBasicProfile;
using BloodBank.Application.Features.Donor.Query.GetDonorBasicProfile;
using BloodBank.Application.Features.Donor.Query.GetDonorProfile;
using BloodBank.Domain.Features.Donor;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{
    [Route("api/donors")]
    [Authorize]
    public class DonorController(ISender sender,IUser user):ApiContorller
    {

        [Authorize(Roles ="Donor")]
        [HttpPut("health-file")]
        public async Task<IActionResult>CompleteDonorHealthProfile(SetupDonorHelthProfileCommand request , CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);

            return result.Match(x => Success(x, "Donor Health ProfileCompleted Successfully"),Problem);


        }
        [Authorize(Roles ="Donor")]
        [HttpGet("health-file")]
        public async Task<IActionResult>GetDonorHealthProfile(  CancellationToken cancellationToken)
        {
            var id = user.Id;
            var result = await sender.Send(new GetDonorHealthProfileQuery(id!), cancellationToken);

            return result.Match(x => Success(x, "Donor Health Retrived Successfully"),Problem);


        }
        [Authorize(Roles ="Donor")]
        [HttpGet("file")]
        public async Task<IActionResult>GetDonorBasicProfile(  CancellationToken cancellationToken)
        {
            
            var result = await sender.Send(new GetDonorBasicProfileQuery(), cancellationToken);

            return result.Match(x => Success(x, "Donor Profile Retrived Successfully"),Problem);


        }
        [Authorize(Roles ="Donor")]
        [HttpPatch("file")]
        public async Task<IActionResult>UpdateDonorBasicProfile( [FromBody]UpdateDonorBasicProfileCommand request ,CancellationToken cancellationToken)
        {
            
            var result = await sender.Send(request, cancellationToken);

            return result.Match(x => Success(x, "Donor Profile UpdatedSuccessfully"),Problem);


        }

    }
}
