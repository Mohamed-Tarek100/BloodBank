using BloodBank.Application.Features.Identity.Command.ConfirmEmail;
using BloodBank.Application.Features.Identity.Command.ForgetPassword;
using BloodBank.Application.Features.Identity.Command.Register;
using BloodBank.Application.Features.Identity.Command.ResetPassword;
using BloodBank.Application.Features.Identity.Query.GenerateToken;
using BloodBank.Application.Features.Identity.Query.Get_Me;
using BloodBank.Application.Features.Identity.Query.RefreshToken;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodBank.Api.Controllers
{

    [Route("api/auth")]
    public class AuthController(ISender sender):ApiContorller
    {
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody]RegisterCommand request, CancellationToken cancellationToken)
        {
            var command = new RegisterCommand(request.FullName,request.Phone,request.Email,request.Password,request.Governorate,request.City,request.UserType);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                 x => Success(x,"Registration successful. Please check your email to activate your account."),
                  Problem
              );

        }


        [HttpPost("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var command = new ConfirmEmailCommand(request.userId, request.code);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(() => Success("Confirm Email Go Successfully"), Problem);

        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] GenerateTokenQuery tokenQuery, CancellationToken cancellationToken)
        {
            var result = await sender.Send(tokenQuery, cancellationToken);

            return result.Match(x => Success(x,"Login Go Successfully"), Problem);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenQuery query, CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.Match(x => Success(x,"Refresh Token Go Successfully"), Problem);
        }


        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordCommand command, CancellationToken cancellationToken)
        {

            var result = await sender.Send(command, cancellationToken);

            return result.Match(() => Success("Please Check Your Email"), Problem);
        }

        [HttpPost("reset-paasword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken)
        {

            var result = await sender.Send(command, cancellationToken);

            return result.Match(() => Success("Password Changed Successfully"), Problem);
        }

        [HttpGet("test-patient")]
        [Authorize(Roles = "Patient")]
        public IActionResult TestPatient()
        {
            return Ok("Patient access granted");
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetMeQuery(), cancellationToken);
            return result.Match(x => Success(x, "Current user retrieved successfully."), Problem);
        }


    }
}
