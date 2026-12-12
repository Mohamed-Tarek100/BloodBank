using BloodBank.Application.Features.Admin.Command.CreateHospitalAccount;
using BloodBank.Application.Features.Admin.Command.UpdateHospital;
using BloodBank.Application.Features.Admin.Command.VerifyHospital;
using BloodBank.Application.Features.Admin.Query.GetHospitalById;
using BloodBank.Application.Features.Admin.Query.GetHospitals;
using BloodBank.Application.Features.Identity.Command.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace BloodBank.Api.Controllers
{
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController(ISender sender):ApiContorller
    {

        [HttpPost("hospital")]
        public async Task<IActionResult> CreateHospitalAccount([FromBody] CreateHospitalAccountCommand command, CancellationToken cancellationToken)
        {
           
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
            x => CreatedResponse(
                x,
                "Hospital created successfully."
            ),
            Problem
        );

        }



        [HttpGet("hospitals/{id:guid}")]
         //[OutputCache(Duration = 60, Tags=new []{"hospitals"})]
        public async  Task<IActionResult> GetHospitalById([FromRoute] Guid Id,CancellationToken cancellationToken)
        {
            var query = new GetHospitalByIdQuery(Id);

            var result= await sender.Send(query, cancellationToken);

            return result.Match(x => Success(x, "Get Hospital By Id Go Successfuly"), Problem);

        }
        [HttpGet("hospitals")]
        public async Task<IActionResult> GetHospitals(
        [FromQuery] GetHospitalsQuery query,
        CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.Match(
                hospitals => Success(hospitals, "Hospitals retrieved successfully."),
                Problem
            );
        }

        [HttpPatch("hospitals/{id:guid}/verify")]
        public async Task<IActionResult>VerifyHospital([FromRoute]Guid id, [FromBody] VerifyHospitalRequest verified, CancellationToken cancellationToken)
        {
            var command = new VerifyHospitalCommand(id,verified);
            var result=await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Verified Go Successfully"),Problem);
        }
        [HttpPatch("hospitals/{id:guid}")]
        public async Task<IActionResult>UpdateHospital([FromRoute]Guid id, [FromBody]UpdateHospitalCommand request, CancellationToken cancellationToken)
        {
            var command = new UpdateHospitalCommand(
                id,
                request.name,
                request.License,
                request.Phone,
                request.Email,
                request.Beds,
                request.City,
                request.Governorate,
                request.Latitude,
                request.Longitude,
                request.Address);
            var result=await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Update Go Successfully"),Problem);
        }


    }
}
