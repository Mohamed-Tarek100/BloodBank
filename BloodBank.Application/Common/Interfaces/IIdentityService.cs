using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<Result> Register(string FullName,string Phone,string Email, string Governorate ,string District,string Password); 
                                                                                
    }
}
