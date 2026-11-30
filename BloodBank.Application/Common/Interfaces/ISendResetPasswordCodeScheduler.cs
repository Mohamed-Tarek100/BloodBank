using BloodBank.Application.Features.Identity.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface ISendResetPasswordCodeScheduler
    {
        void Enqueue(AppUserConfimationEmailDto user, string code);
    }
}
