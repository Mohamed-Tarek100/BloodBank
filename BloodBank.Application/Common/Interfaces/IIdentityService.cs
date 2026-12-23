using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<Result<string>> Register(string FullName,string Phone,string Email, string Governorate ,string City,UserTypes userTypes,string Password);
        Task<Result> ConfirmEmail(string UserId, string Code);

         Task<Result<AppUserDto>> AuthenticateAsync(string email, string Password);

        Task<Result<AppUserDto>> GetUserByIdAsync(string UserId, CancellationToken ct);
        Task<Result<AppUserDtoExtend>> GetUserByIdAsyncIgnoringRolesAndClaims(string UserId, CancellationToken ct);// plus phone and ignore roles , claims

        Task<Result> SendResentPasswordCodeAsync(string Email);

        Task<Result> ResetPasswordAsync(string Email, string code, string newPassword);

        Task<Result<HospitalAspUserDto>> CreateConfirmedUserAsync(string email,string phone,string fullName,string password,string role,CancellationToken ct);
        Task<Result<HospitalAspUserDto>> UpdateHospitalAspIdentityAsync(string UserId,string? email,string ?phone,CancellationToken ct);

        Task<Result<AppUserDtoExtend>> UpdateUserBasicInfoAsync(string UserId, string? fullName, string? phone, CancellationToken ct);

        Task<Result< IReadOnlyDictionary<string, HospitalAspUserDto>>>GetHospitalUsersByIdsAsync(
        IEnumerable<string> userIds,
        CancellationToken cancellationToken);


        Task<IReadOnlyCollection<string>> GetUserIdsInRoleAsync(string Role, CancellationToken cancellationToken);

    }

}
