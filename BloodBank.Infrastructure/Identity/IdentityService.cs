using Azure.Core;
using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Result;
using BloodBank.Infrastructure.BackgroundJobs.Models;
using BloodBank.Infrastructure.Data;
using BloodBank.Infrastructure.Errors;
using BloodBank.Infrastructure.Identity.Constants;
using BloodBank.Infrastructure.Identity.Models;
using Hangfire.Common;
using Hangfire.States;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity
{
    public class IdentityService(UserManager<AppUser> userManager,
        ILogger<IdentityService> logger,
        IEmailConfirmationEmailScheduler emailConfirmationEmailScheduler,
        IHttpContextAccessor httpContextAccessor,
        SignInManager<AppUser> signInManager,
        ISendResetPasswordCodeScheduler sendResetPasswordCodeScheduler,
        AppDbContext context) : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly ILogger<IdentityService> _logger = logger;
        private readonly IEmailConfirmationEmailScheduler _emailConfirmationEmailScheduler = emailConfirmationEmailScheduler;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly SignInManager<AppUser> _signInManager = signInManager;
        private readonly ISendResetPasswordCodeScheduler _sendResetPasswordCodeScheduler = sendResetPasswordCodeScheduler;
        private readonly AppDbContext _context = context;

        public async Task<Result<string>> Register(string FullName, string Phone, string email, string Governorate, string City,UserTypes userTypes ,string Password)
        {
            var isEmailExist = await _userManager.Users.AnyAsync(x => x.Email == email);
            if (isEmailExist)
            {
                _logger.LogError("Email{Email} Is Exist In Data Base", email);
                return InfrastructureErrors.DuplicatedEmail;
            }

            var isPhoneExist = await _userManager.Users.AnyAsync(x => x.PhoneNumber == Phone);

            if(isPhoneExist)
            {
                return InfrastructureErrors.DuplicatedPhone;
            }


            var user = new AppUser
            {
                Email = email,
                PhoneNumber=Phone,
                FullName=FullName,
               
                UserName = email
            };



            var result = await _userManager.CreateAsync(user, Password);



            if (!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);

            }

           var resultRole= await _userManager.AddToRoleAsync(user, userTypes.ToString());
            if(!resultRole.Succeeded)
            {
                await userManager.DeleteAsync(user);   // Rollback يدوي
                var error = resultRole.Errors.First();
                return Error.Failure(error.Code,error.Description);
            }


            // generate verfication code to confirm email 
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            
            

            var userConfirmation = new Application.Features.Identity.Dtos.AppUserConfimationEmailDto
            {
                Email = user.Email,
                FirstName = user.FullName,
                LastName = user.FullName,
                Userid = user.Id,
            };

            try
            {
                _emailConfirmationEmailScheduler.Enqueue(userConfirmation, code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue register email job for user_{Id}", user.Id);
            }
            //await EmailConfirmation(user, code);

            return user.Id;
        }

        public async Task<Result> ConfirmEmail(string UserId, string Code)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user is null)
                return InfrastructureErrors.UserNotFound;

            if (await _userManager.IsLockedOutAsync(user))
                return InfrastructureErrors.InvalidCode; 

            var result = await _userManager.ConfirmEmailAsync(user, Code.Trim());

            if (!result.Succeeded)
            {
                await _userManager.AccessFailedAsync(user);
                return InfrastructureErrors.InvalidCode;
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            return Result.Success;

        }

        public async Task<Result<AppUserDto>> AuthenticateAsync(string email, string Password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Error.NotFound("User_Not_Found", $"User with email {UtilityService.MaskEmail(email)} not found");
            }

            if (!user.EmailConfirmed)
            {
                return Error.Conflict("Email_Not_Confirmed", $"email '{UtilityService.MaskEmail(email)}' not confirmed");
            }

            //var checkpassword = await _userManager.CheckPasswordAsync(user, Password);
            //if (!checkpassword)
            //{
            //    return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            //}

            var checkPassword = await _signInManager.PasswordSignInAsync(email, Password, false, true);
            if (checkPassword.IsLockedOut)
            {
                return InfrastructureErrors.LockoutUser;
            }
            if (!checkPassword.Succeeded)
            {
                return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            }

            return new AppUserDto(user.Id, user.Email!, user.FullName, await _userManager.GetRolesAsync(user), await _userManager.GetClaimsAsync(user));
        }

        public async Task<Result<AppUserDto>> GetUserByIdAsync(string UserId, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(UserId) ?? throw new InvalidOperationException(nameof(UserId)); ;


            var roles = await _userManager.GetRolesAsync(user);

            var calims = await _userManager.GetClaimsAsync(user);


            return new AppUserDto(user.Id, user.Email!, user.FullName, roles, calims);
        }

        public async Task<Result> SendResentPasswordCodeAsync(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user is null)
            {
                // misleading 
                return Result.Success;
            }
            if (!user.EmailConfirmed)
            {
                return InfrastructureErrors.EmailNotConfirmed;
            }

            var userConfirmation = new AppUserConfimationEmailDto
            {
                FirstName = user.FullName,
                LastName = user.FullName,
                Userid = user.Id,
                Email = user.Email!,

            };
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            

            try
            {
                _sendResetPasswordCodeScheduler.Enqueue(userConfirmation, code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue Forget Password Email job for user_{Id}", user.Id);
            }

            // await SendResetEmailAsync(user, code)   ;

            return Result.Success;
        }


        public async Task<Result> ResetPasswordAsync(string email, string code, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return InfrastructureErrors.InvalidCode;

            var result = await _userManager.ResetPasswordAsync(user, code.Trim(), newPassword);

            if (result.Succeeded)
                return Result.Success;

            
            foreach (var e in result.Errors)
                _logger.LogWarning("ResetPassword failed for {UserId}: {Code} - {Desc}", user.Id, e.Code, e.Description);

           
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
                return InfrastructureErrors.InvalidCode;

            
            var error = result.Errors.First();
            return Error.Failure(error.Code, error.Description);
        }

        public async Task<Result<HospitalAspUserDto>> CreateConfirmedUserAsync(string email, string phone, string fullName, string password, string role, CancellationToken ct)
        {
            var isEmailExist = await _userManager.Users.AnyAsync(x => x.Email == email);
            if (isEmailExist)
            {
                _logger.LogError("Email{Email} Is Exist In Data Base", email);
                return InfrastructureErrors.DuplicatedEmail;
            }

            var isPhoneExist = await _userManager.Users.AnyAsync(x => x.PhoneNumber == phone);

            if (isPhoneExist)
            {
                return InfrastructureErrors.DuplicatedPhone;
            }


            var user = new AppUser
            {
                Email = email,
                PhoneNumber = phone,
                FullName = fullName,
                EmailConfirmed=true,
                UserName = email
            };



            var result = await _userManager.CreateAsync(user, password);



            if (!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);

            }

            var resultRole = await _userManager.AddToRoleAsync(user, role);
            if (!resultRole.Succeeded)
            {
                await userManager.DeleteAsync(user);   // Rollback 
                var error = resultRole.Errors.First();
                return Error.Failure(error.Code, error.Description);
            }


            var response = new HospitalAspUserDto(user.Email, user.PhoneNumber,user.Id);


            return response;
        }

        public async Task<Result<AppUserDtoExtend>> GetUserByIdAsyncIgnoringRolesAndClaims(string UserId, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(UserId) ;

            if(user is null)
            {
                return InfrastructureErrors.UserNotFound;
            }


            return new AppUserDtoExtend(user.Id, user.Email!, user.FullName,user.PhoneNumber!);
        }

        public async Task<Result<IReadOnlyDictionary<string, HospitalAspUserDto>>> GetHospitalUsersByIdsAsync(IEnumerable<string> userIds, CancellationToken cancellationToken)
        {
            var ids = userIds.Distinct().ToList();

            if (ids.Count == 0)
                return new Dictionary<string, HospitalAspUserDto>();

            var users = await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.PhoneNumber
                })
                .ToListAsync(cancellationToken);

            if(users is null)
            {
                return InfrastructureErrors.UserNotFound;
            }

            return users.ToDictionary(
                u => u.Id,
                u => new HospitalAspUserDto(u.Email!, u.PhoneNumber!, u.Id));
                
        }

        public async Task<Result<HospitalAspUserDto>> UpdateHospitalAspIdentityAsync(string UserId, string? email, string? phone, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(UserId);

            if(user is null)
            {
                return InfrastructureErrors.UserNotFound;
            }

            if(!string.IsNullOrWhiteSpace(email))
            {
                
                var EmailExist = await _userManager.Users.AnyAsync(x => x.Email == email && x.Id != UserId, ct);
                if (EmailExist)
                {
                    return InfrastructureErrors.DuplicatedEmail;
                }
                user.Email = email;
                user.UserName = email;
            }

            if(!string.IsNullOrWhiteSpace(phone))
            {
                var PhoneExist = await _userManager.Users.AnyAsync(x => x.PhoneNumber == phone && x.Id !=UserId, ct);
                if(PhoneExist)
                {
                    return InfrastructureErrors.DuplicatedPhone;
                }
                
                user.PhoneNumber=phone;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return InfrastructureErrors.IdentityUpdateHospitalFailed;

            return new HospitalAspUserDto(user.Email!, user.PhoneNumber!, user.Id);



        }

        public async Task<Result<AppUserDtoExtend>> UpdateUserBasicInfoAsync(string UserId, string? fullName, string? phone, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(UserId);

            if (user is null)
                return Error.NotFound("User.NotFound", "This user was not found.");

            if (!string.IsNullOrWhiteSpace(fullName))
                user.FullName = fullName.Trim();

            if (!string.IsNullOrWhiteSpace(phone))
            {
                var phoneExists = await _userManager.Users
                    .AnyAsync(x => x.PhoneNumber == phone && x.Id != UserId, ct);

                if (phoneExists)
                    return Error.Conflict("Phone.Exist", "Phone is already used.");

                user.PhoneNumber = phone.Trim();
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return Error.Unexpected("User.Update.Failed", "User update failed.");

            return new AppUserDtoExtend(user.Id, user.Email!, user.FullName, user.PhoneNumber!);
        }


        public async Task<IReadOnlyCollection<string>> GetUserIdsInRoleAsync(string Role, CancellationToken cancellationToken)
        {
            IReadOnlyCollection<string> ids = await (
                                                      from ur in _context.UserRoles
                                                      join r in _context.Roles on ur.RoleId equals r.Id
                                                      where r.Name == Role
                                                      select ur.UserId
                                                   ).Distinct().ToListAsync(cancellationToken);

            return  ids;


        }

    }
}
