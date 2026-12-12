using BloodBank.Application.Features.Hospital.Query.GetPublicActiveHospital;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{
    [Route("api/hospitals")]
    [Authorize]
    public class HospitalController(ISender sender):ApiContorller
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult>GetActivePublicHospitals(CancellationToken cancellationToken)
        {
            var query = new GetPublicActiveHospitalsQuery();
            var result = await sender.Send(query, cancellationToken);

            return result.Match(x => Success(x, "Get Public Hospitals Go Successfully"),Problem);

        }
    }
}
