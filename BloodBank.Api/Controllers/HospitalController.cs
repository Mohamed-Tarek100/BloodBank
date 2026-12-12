using BloodBank.Application.Features.Hospital.Command.UpdateHospitalProfile;
using BloodBank.Application.Features.Hospital.Query.GetPublicActiveHospital;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{
    [Route("api/hospitals")]
    [Authorize]
    public class HospitalController(ISender sender) : ApiContorller
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetActivePublicHospitals(CancellationToken cancellationToken)
        {
            var query = new GetPublicActiveHospitalsQuery();
            var result = await sender.Send(query, cancellationToken);

            return result.Match(x => Success(x, "Get Public Hospitals Go Successfully"), Problem);

        }

        [HttpPatch("profile")]
        [Authorize(Roles ="Hospital")]
        public async Task<IActionResult> UpdateHospitalProfile([FromBody]UpdateHospitalProfileCommand request,CancellationToken cancellationToken)
        {
            var command = new UpdateHospitalProfileCommand( request.phone, request.email, request.beds);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Profile Hospitals Go Successfully"), Problem);

        }


    }
}
