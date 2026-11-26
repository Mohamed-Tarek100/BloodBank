using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using BloodBank.Infrastructure.Errors;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity
{
    public class IdentityService(UserManager<AppUser> userManager,ILogger<IdentityService>logger) : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly ILogger<IdentityService> _logger = logger;

        public async Task<Result> Register(string FullName, string Phone, string email, string Governorate, string District, string Password)
        {
            var isEmailExist = await _userManager.Users.AnyAsync(x => x.Email == email);
            if (isEmailExist)
            {
                _logger.LogError("Email{Email} Is Exist In Data Base", email);
                return InfrastructureErrors.DuplicatedEmail;
            }

            var user = new AppUser
            {
                Email = email,
                PhoneNumber=Phone,
                FullName=FullName,
                Governorate=Governorate,
                District=District
               ,
                UserName = email
            };



            var result = await _userManager.CreateAsync(user, Password);

            if (!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);

            }
            // generate verfication code to confirm email 
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var job = Job.FromExpression<IdentityService>(x => x.EmailConfirmation(user, code));

            _jobClient.Create(
                job,
                new EnqueuedState(HangfireQueues.Emails));
            //await EmailConfirmation(user, code);

            return true;
        }
    }
}
