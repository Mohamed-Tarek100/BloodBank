using BloodBank.Api.Contracts.Requests.Patient;
using BloodBank.Application.Features.Donor.Command.SteupDonorHelthProfile;
using BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest;
using BloodBank.Application.Features.PatientRequest.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{
    [Route("api/patients")]
    [Authorize]
    public class PatientController(ISender sender):ApiContorller
    {
        [Authorize(Roles = "Patient")]
        [HttpPost("requests")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreatePatientBloodRequest([FromForm] CreateBloodRequestForm form,CancellationToken cancellationToken)
        {
            await using var imageStream = form.Imaged.OpenReadStream();
            await using var pdfStream = form.Pdf?.OpenReadStream();

            var image = new FileDto(imageStream,form.Imaged.FileName,form.Imaged.ContentType,form.Imaged.Length);

            var pdf = form.Pdf is null
                ? null
                : new FileDto(pdfStream!,form.Pdf.FileName,form.Pdf.ContentType,form.Pdf.Length);

            var command = new CreateBloodRequestCommand(form.BloodTypes,form.BloodUnits,form.Urgency,form.Reason,form.HospitalId,
                image,
                pdf);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x => Success(x, "Blood request created successfully"), Problem);
        }
    }
}
